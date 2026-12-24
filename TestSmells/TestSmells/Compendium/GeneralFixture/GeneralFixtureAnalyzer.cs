using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace TestSmells.Compendium.GeneralFixture
{
    public class GeneralFixtureAnalyzer
    {
        public const string DiagnosticId = "GeneralFixture";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        /// <summary>
        /// Unlike the other smells this one works per test class, not per test method: from the compilation start it registers a
        /// symbol action over named types. Does nothing if TestInitializeAttribute cannot be resolved.
        /// </summary>
        internal static void RegisterClassAnalysis(CompilationStartAnalysisContext context, INamedTypeSymbol testClassAttr, INamedTypeSymbol testMethodAttr)
        {
            var initTestMethodAttr = context.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.TestInitializeAttribute");
            if (initTestMethodAttr is null) { return; }
            // Without the Ignore attribute no test is left out for being ignored.
            var ignoreAttr = context.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.IgnoreAttribute");
            // Without the ClassInitialize attribute there are no such methods to look at.
            var classInitAttr = context.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.ClassInitializeAttribute");

            // What each method refers to and assigns, shared by the classes of the compilation (a base class is read once).
            var methodFacts = new ConcurrentDictionary<IMethodSymbol, MethodFacts>(SymbolEqualityComparer.Default);

            context.RegisterSymbolAction(AnalyzeClass(testClassAttr, initTestMethodAttr, classInitAttr, testMethodAttr, ignoreAttr, methodFacts), SymbolKind.NamedType);
        }

        /// <summary>
        /// Returns the action for a type: for a [TestClass] (that is not [Ignore]d, nor has an [Ignore]d base class) it finds what the setup of the
        /// class sets (see <see cref="SetupMethods"/>), and reports, for every test declared in the class that is not [Ignore]d, each
        /// assignment of a fixture member that the test does not use, at that assignment (a member assigned twice is reported twice).
        /// A test uses a member when it refers to it, in its own body or in the methods and property accessors it reaches in the
        /// class and its base classes, or when it uses a member that the member was set up from (<c>_sut = new Sut(_mock)</c> makes
        /// a use of _sut a use of _mock). Other classes are skipped.
        /// </summary>
        private static Action<SymbolAnalysisContext> AnalyzeClass(INamedTypeSymbol testClassAttr, INamedTypeSymbol initTestMethodAttr,
            INamedTypeSymbol classInitAttr, INamedTypeSymbol testMethodAttr, INamedTypeSymbol ignoreAttr, ConcurrentDictionary<IMethodSymbol, MethodFacts> methodFacts)
        {
            return (SymbolAnalysisContext context) =>
            {
                var classSymbol = (INamedTypeSymbol)context.Symbol;
                if (!TestUtils.AttributeIsInSymbol(testClassAttr, classSymbol)) { return; }
                // MSTest also skips the tests of a class that has an [Ignore]d base class.
                for (var type = classSymbol; type != null; type = type.BaseType)
                {
                    if (IsIgnored(ignoreAttr, type)) { return; }
                }

                var fixture = new Fixture(context.Compilation, classSymbol, methodFacts);

                var setupMethods = SetupMethods(fixture, initTestMethodAttr, classInitAttr);
                if (setupMethods.Count == 0) { return; }

                var tests = classSymbol.GetMembers().OfType<IMethodSymbol>()
                    .Where(method => TestUtils.AttributeIsInSymbol(testMethodAttr, method) && !IsIgnored(ignoreAttr, method))
                    .ToList();
                if (tests.Count == 0) { return; }

                // The assignments of fixture members that the setup methods make, directly or in the methods they call
                var setups = new List<Setup>();
                foreach (var setupMethod in setupMethods)
                {
                    foreach (var facts in fixture.Reach(new[] { setupMethod }))
                    {
                        foreach (var assignment in facts.Assignments)
                        {
                            var member = assignment.Targets.FirstOrDefault(fixture.IsMember);
                            if (member == null) { continue; }
                            if (setups.Any(s => s.Assignment.Location == assignment.Location && TestUtils.SymbolEquals(s.Member, member))) { continue; }
                            setups.Add(new Setup(member, assignment, setupMethod));
                        }
                    }
                }

                var setupsOfMember = setups.GroupBy(s => s.Member, SymbolEqualityComparer.Default).ToDictionary(g => g.Key, g => g.ToList(), SymbolEqualityComparer.Default);

                foreach (var test in tests)
                {
                    var used = UsedMembers(fixture, test, setupsOfMember);
                    foreach (var setup in setups.Where(s => !used.Contains(s.Member)))
                    {
                        var diagnostic = Diagnostic.Create(Rule, setup.Assignment.Location, properties: TestUtils.ImmProperty("MethodName", setup.SetupMethod.ToString()), setup.Member.Name, test.Name);
                        context.ReportDiagnostic(diagnostic);
                    }
                }
            };
        }

        /// <summary>
        /// The methods that MSTest runs to set up the tests of the class, from each class of the hierarchy that has code (see
        /// <see cref="Fixture.HasCode"/>): the constructor without parameters, which the test object is made
        /// with, the [TestInitialize] methods, which run before each test, and the [ClassInitialize] methods, which run once before
        /// the tests (see <see cref="IsClassInitializeOf"/>). Constructors with parameters only count when one of these calls them
        /// (<c>: base(x)</c>). Field initializers are not setup: they often only hold shared values.
        /// </summary>
        private static List<IMethodSymbol> SetupMethods(Fixture fixture, INamedTypeSymbol initTestMethodAttr, INamedTypeSymbol classInitAttr)
        {
            var classSymbol = fixture.Hierarchy[0];
            var setupMethods = new List<IMethodSymbol>();
            foreach (var type in fixture.Hierarchy.Where(fixture.HasCode))
            {
                setupMethods.AddRange(type.InstanceConstructors.Where(constructor => constructor.Parameters.Length == 0 && !constructor.IsImplicitlyDeclared));
                setupMethods.AddRange(type.GetMembers().OfType<IMethodSymbol>().Where(method =>
                    TestUtils.AttributeIsInSymbol(initTestMethodAttr, method) || IsClassInitializeOf(method, classSymbol, classInitAttr)));
            }
            return setupMethods;
        }

        /// <summary>
        /// True for a [ClassInitialize] method that MSTest runs for the test class: one of the class itself, or one of a base class
        /// that says <c>InheritanceBehavior.BeforeEachDerivedClass</c>.
        /// </summary>
        private static bool IsClassInitializeOf(IMethodSymbol method, INamedTypeSymbol classSymbol, INamedTypeSymbol classInitAttr)
        {
            if (classInitAttr is null || !TestUtils.AttributeIsInSymbol(classInitAttr, method)) { return false; }

            return TestUtils.SymbolEquals(method.ContainingType, classSymbol)
                || method.GetAttributes().SelectMany(attribute => attribute.ConstructorArguments).Any(IsBeforeEachDerivedClass);
        }

        private static bool IsBeforeEachDerivedClass(TypedConstant argument)
        {
            return argument.Type != null && argument.Type.GetMembers("BeforeEachDerivedClass").OfType<IFieldSymbol>()
                .Any(field => Equals(field.ConstantValue, argument.Value));
        }

        private static bool IsIgnored(INamedTypeSymbol ignoreAttr, ISymbol symbol)
        {
            return ignoreAttr != null && TestUtils.AttributeIsInSymbol(ignoreAttr, symbol);
        }

        /// <summary>
        /// The members that the test uses: what it refers to itself or through the methods it reaches, and, for each such member that
        /// the setup methods assign, what is referred to in the value that it is assigned from (also through the methods reached there).
        /// </summary>
        private static HashSet<ISymbol> UsedMembers(Fixture fixture, IMethodSymbol test, Dictionary<ISymbol, List<Setup>> setupsOfMember)
        {
            var used = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var pending = new Queue<ISymbol>();
            void Use(ISymbol member)
            {
                if (used.Add(member)) { pending.Enqueue(member); }
            }

            foreach (var facts in fixture.Reach(new[] { test }))
            {
                foreach (var member in facts.Members) { Use(member); }
            }
            while (pending.Count > 0)
            {
                if (!setupsOfMember.TryGetValue(pending.Dequeue(), out var setups)) { continue; }
                foreach (var setup in setups)
                {
                    foreach (var member in setup.Assignment.ValueMembers) { Use(member); }
                    foreach (var facts in fixture.Reach(setup.Assignment.ValueCalls))
                    {
                        foreach (var member in facts.Members) { Use(member); }
                    }
                }
            }
            return used;
        }

        /// <summary>An assignment to a fixture member in a setup method, or in a method that it calls.</summary>
        private sealed class Setup
        {
            public Setup(ISymbol member, Assignment assignment, IMethodSymbol setupMethod)
            {
                Member = member;
                Assignment = assignment;
                SetupMethod = setupMethod;
            }

            public ISymbol Member { get; }
            public Assignment Assignment { get; }
            public IMethodSymbol SetupMethod { get; }
        }

        /// <summary>
        /// A test class, with what is needed to follow a test or a setup method into the other methods of the class: the class and its
        /// base classes, the fields and auto-properties that they declare (the fixture members, a <c>TestContext</c> excepted), and
        /// the facts about each method.
        /// </summary>
        private sealed class Fixture
        {
            private readonly Compilation compilation;
            private readonly ConcurrentDictionary<IMethodSymbol, MethodFacts> methodFacts;
            private readonly HashSet<INamedTypeSymbol> typesInSource = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
            private readonly HashSet<ISymbol> members = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

            /// <summary>The class, then its base classes.</summary>
            public List<INamedTypeSymbol> Hierarchy { get; } = new List<INamedTypeSymbol>();

            public Fixture(Compilation compilation, INamedTypeSymbol classSymbol, ConcurrentDictionary<IMethodSymbol, MethodFacts> methodFacts)
            {
                this.compilation = compilation;
                this.methodFacts = methodFacts;
                for (var type = classSymbol; type != null; type = type.BaseType)
                {
                    Hierarchy.Add(type);
                    if (type.DeclaringSyntaxReferences.Any(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree)))
                    {
                        typesInSource.Add(type.OriginalDefinition);
                    }
                    foreach (var field in type.GetMembers().OfType<IFieldSymbol>())
                    {
                        // Keeping the TestContext that MSTest hands over is not setting up a fixture.
                        if (IsTestContext(field.Type)) { continue; }
                        members.Add(field.OriginalDefinition);
                        // The backing field of an auto-property stands for the property.
                        if (field.AssociatedSymbol is IPropertySymbol property) { members.Add(property.OriginalDefinition); }
                    }
                }
            }

            private static bool IsTestContext(ITypeSymbol type)
            {
                return type.Name == "TestContext" && type.ContainingNamespace?.ToDisplayString() == "Microsoft.VisualStudio.TestTools.UnitTesting";
            }

            /// <summary>
            /// True for a class of the hierarchy whose code can be read and followed into: it is in this compilation. A base class from
            /// a DLL has no code, and the code of a base class in another project of the solution cannot be read from here.
            /// </summary>
            public bool HasCode(INamedTypeSymbol type) => typesInSource.Contains(type.OriginalDefinition);

            public bool IsMember(ISymbol symbol)
            {
                return members.Contains(symbol);
            }

            /// <summary>
            /// The facts about the given methods and about every method of the class or its base classes that they call, refer to or
            /// reach through a property, transitively. A method of another class is not followed: a private or
            /// protected member is out of its reach anyway, but a use of an internal or public field or property through such a method
            /// is not seen, so the member is reported as not used.
            /// </summary>
            public List<MethodFacts> Reach(IEnumerable<IMethodSymbol> start)
            {
                var reached = new List<MethodFacts>();
                var visited = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
                var pending = new Stack<IMethodSymbol>(start.Where(CanFollow).Select(method => method.OriginalDefinition));
                while (pending.Count > 0)
                {
                    var method = pending.Pop();
                    if (!visited.Add(method)) { continue; }
                    var facts = methodFacts.GetOrAdd(method, m => MethodFacts.Create(compilation, m));
                    reached.Add(facts);
                    foreach (var call in facts.Calls.Where(CanFollow)) { pending.Push(call); }
                }
                return reached;
            }

            private bool CanFollow(IMethodSymbol method)
            {
                return HasCode(method.ContainingType);
            }
        }

        /// <summary>
        /// What one method does with the fields and properties: the symbols it refers to, the methods it calls or refers to (the
        /// accessors of a property it refers to are among them) and the assignments it makes. Made from the code of the method, read
        /// through the semantic model, so it also works for a method of another class or file. The symbols are original definitions.
        /// </summary>
        private sealed class MethodFacts
        {
            /// <summary>Every field and property that the method refers to, whatever it does with it. <c>nameof(x)</c> does not count.</summary>
            public HashSet<ISymbol> Members { get; } = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

            public HashSet<IMethodSymbol> Calls { get; } = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);

            /// <summary>
            /// The assignments to fields and properties, as an assignment of any kind, <c>++</c>/<c>--</c> or an <c>out</c>/<c>ref</c>
            /// argument. Not the ones in a lambda or a local function: they run when the delegate is called, not with the method (a
            /// local function that the method calls is a method of its own here).
            /// </summary>
            public List<Assignment> Assignments { get; } = new List<Assignment>();

            public static MethodFacts Create(Compilation compilation, IMethodSymbol method)
            {
                var facts = new MethodFacts();
                foreach (var reference in method.DeclaringSyntaxReferences)
                {
                    var node = reference.GetSyntax();
                    var operation = compilation.GetSemanticModel(node.SyntaxTree).GetOperation(node);
                    if (operation is ILocalFunctionOperation)
                    {
                        // The body of the local function is the method here, so what it assigns counts.
                        foreach (var child in operation.ChildOperations) { facts.Scan(child, false); }
                    }
                    else if (operation != null)
                    {
                        facts.Scan(operation, false);
                    }
                }
                return facts;
            }

            private void Scan(IOperation operation, bool inFunction)
            {
                if (!NoteReferences(operation, Members, Calls)) { return; }
                if (operation is IAnonymousFunctionOperation || operation is ILocalFunctionOperation) { inFunction = true; }
                if (!inFunction) { RecordAssignment(operation); }
                foreach (var child in operation.ChildOperations) { Scan(child, inFunction); }
            }

            private void RecordAssignment(IOperation operation)
            {
                switch (operation)
                {
                    case IAssignmentOperation assignment:
                        // Simple, compound (+=), coalesce (??=) and deconstruction assignments
                        Record(assignment.Target, new[] { assignment.Value }, assignment.Syntax);
                        break;
                    case IIncrementOrDecrementOperation incrementOrDecrement:
                        Record(incrementOrDecrement.Target, Array.Empty<IOperation>(), incrementOrDecrement.Syntax);
                        break;
                    case IArgumentOperation argument when argument.Parent is IInvocationOperation invocation
                        && (argument.Parameter?.RefKind == RefKind.Out || argument.Parameter?.RefKind == RefKind.Ref):
                        // What is assigned is made from the other arguments
                        Record(argument.Value, invocation.Arguments.Where(other => other != argument).Select(other => other.Value), argument.Syntax);
                        break;
                }
            }

            private void Record(IOperation target, IEnumerable<IOperation> values, SyntaxNode syntax)
            {
                var targets = new List<ISymbol[]>();
                CollectTargets(target, targets);
                if (targets.Count == 0) { return; }

                var valueMembers = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                var valueCalls = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
                foreach (var value in values) { CollectReferences(value, valueMembers, valueCalls); }
                foreach (var chain in targets)
                {
                    Assignments.Add(new Assignment(chain, syntax.GetLocation(), valueMembers, valueCalls));
                }
            }

            /// <summary>
            /// The field or property that is assigned, for each element of a deconstruction. As a chain: the member, and, if it is a
            /// member of a value type held in a field or property (<c>_s.X = 1</c>), that field or property after it, because
            /// assigning a member of a struct changes the struct.
            /// </summary>
            private static void CollectTargets(IOperation target, List<ISymbol[]> chains)
            {
                while (target is IConversionOperation conversion && conversion.IsImplicit) { target = conversion.Operand; }
                if (target is ITupleOperation tuple)
                {
                    foreach (var element in tuple.Elements) { CollectTargets(element, chains); }
                    return;
                }

                var chain = new List<ISymbol>();
                for (var current = target; current != null;)
                {
                    IOperation instance;
                    if (current is IFieldReferenceOperation field)
                    {
                        chain.Add(field.Field.OriginalDefinition);
                        instance = field.Instance;
                    }
                    else if (current is IPropertyReferenceOperation property)
                    {
                        chain.Add(property.Property.OriginalDefinition);
                        instance = property.Instance;
                    }
                    else
                    {
                        break;
                    }
                    current = instance != null && instance.Type != null && instance.Type.IsValueType ? instance : null;
                }
                if (chain.Count > 0) { chains.Add(chain.ToArray()); }
            }

            private static void CollectReferences(IOperation operation, HashSet<ISymbol> members, HashSet<IMethodSymbol> calls)
            {
                if (!NoteReferences(operation, members, calls)) { return; }
                foreach (var child in operation.ChildOperations) { CollectReferences(child, members, calls); }
            }

            /// <summary>
            /// Notes what the operation itself refers to. False when what is inside it is not a use of anything: a <c>nameof</c>.
            /// </summary>
            private static bool NoteReferences(IOperation operation, HashSet<ISymbol> members, HashSet<IMethodSymbol> calls)
            {
                switch (operation)
                {
                    case INameOfOperation _:
                        return false;
                    case IFieldReferenceOperation field:
                        members.Add(field.Field.OriginalDefinition);
                        break;
                    case IPropertyReferenceOperation property:
                        members.Add(property.Property.OriginalDefinition);
                        AddCall(calls, property.Property.GetMethod);
                        AddCall(calls, property.Property.SetMethod);
                        break;
                    case IInvocationOperation invocation:
                        AddCall(calls, invocation.TargetMethod);
                        break;
                    case IMethodReferenceOperation reference:
                        AddCall(calls, reference.Method);
                        break;
                }
                return true;
            }

            private static void AddCall(HashSet<IMethodSymbol> calls, IMethodSymbol method)
            {
                if (method != null) { calls.Add(method.OriginalDefinition); }
            }
        }

        /// <summary>
        /// An assignment to a field or property: where it is, the member that it assigns (see MethodFacts.CollectTargets for the
        /// chain), and what the value that is assigned refers to.
        /// </summary>
        private sealed class Assignment
        {
            public Assignment(ISymbol[] targets, Location location, HashSet<ISymbol> valueMembers, HashSet<IMethodSymbol> valueCalls)
            {
                Targets = targets;
                Location = location;
                ValueMembers = valueMembers;
                ValueCalls = valueCalls;
            }

            public ISymbol[] Targets { get; }
            public Location Location { get; }
            public HashSet<ISymbol> ValueMembers { get; }
            public HashSet<IMethodSymbol> ValueCalls { get; }
        }
    }
}