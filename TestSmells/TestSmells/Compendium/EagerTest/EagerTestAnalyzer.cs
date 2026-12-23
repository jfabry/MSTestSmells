using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace TestSmells.Compendium.EagerTest
{
    public class EagerTestAnalyzer
    {
        public const string DiagnosticId = "EagerTest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        // The parameters that hold what an assertion checks. "action" is the call that Assert.ThrowsException expects to throw.
        // CollectionAssert.IsSubsetOf and IsNotSubsetOf have two: either the "subset" or the "superset" can be the result that is
        // checked ("all I got is allowed", "I got at least these"), and nothing says which one is.
        private static readonly string[] ParamNames =
        {
            "actual",
            "value",
            "condition",
            "collection",
            "action",
            "subset",
            "superset",
        };


        /// <summary>
        /// Where the locals of a test method get their value: the assignments (simple and compound), the variable declarators
        /// with an initializer, the deconstructions, and the calls that pass the local as an out or ref argument. Each entry is
        /// the operation to look at to see what the value comes from, and where the assignment starts in the source.
        /// </summary>
        private sealed class LocalValues
        {
            private readonly Dictionary<ILocalSymbol, List<(int Start, IOperation Value)>> values =
                new Dictionary<ILocalSymbol, List<(int Start, IOperation Value)>>(SymbolEqualityComparer.Default);

            public void Add(ILocalSymbol local, int start, IOperation value)
            {
                if (!values.TryGetValue(local, out var list))
                {
                    list = new List<(int Start, IOperation Value)>();
                    values.Add(local, list);
                }
                list.Add((start, value));
            }

            /// <summary>The values the local got in assignments that start before the given position.</summary>
            public IEnumerable<IOperation> ValuesBefore(ILocalSymbol local, int position)
            {
                if (!values.TryGetValue(local, out var list)) { yield break; }
                foreach (var (start, value) in list)
                {
                    if (start < position) { yield return value; }
                }
            }
        }

        /// <summary>
        /// Walks the test body once and returns where its locals get their values and its invocations of the relevant assertion
        /// methods.
        /// </summary>
        private static (LocalValues, IInvocationOperation[]) Scan(IBlockOperation blockOperation, HashSet<IMethodSymbol> relevantAssertions)
        {
            var locals = new LocalValues();
            var assertions = new List<IInvocationOperation>();
            foreach (var operation in blockOperation.Descendants())
            {
                switch (operation)
                {
                    case ISimpleAssignmentOperation assignment when assignment.Target is ILocalReferenceOperation assigned:
                        locals.Add(assigned.Local, assignment.Syntax.SpanStart, assignment.Value);
                        break;

                    // x += v is also x + v: the operation itself is kept, so that the earlier value of x is followed too.
                    case ICompoundAssignmentOperation compound when compound.Target is ILocalReferenceOperation accumulated:
                        locals.Add(accumulated.Local, compound.Syntax.SpanStart, compound);
                        break;

                    case IVariableDeclaratorOperation declarator when declarator.Initializer != null:
                        locals.Add(declarator.Symbol, declarator.Syntax.SpanStart, declarator.Initializer.Value);
                        break;

                    // var (a, b) = c.Pair(); every local on the left gets the value on the right.
                    case IDeconstructionAssignmentOperation deconstruction:
                        foreach (var deconstructed in deconstruction.Target.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                        {
                            locals.Add(deconstructed.Local, deconstruction.Syntax.SpanStart, deconstruction.Value);
                        }
                        break;

                    case IInvocationOperation invocation:
                        if (TestUtils.MethodIsInList(invocation.TargetMethod, relevantAssertions))
                        {
                            assertions.Add(invocation);
                        }
                        // c.TryGet(out var n): the call sets n.
                        foreach (var argument in invocation.Arguments)
                        {
                            var refKind = argument.Parameter?.RefKind;
                            if (refKind != RefKind.Out && refKind != RefKind.Ref) { continue; }
                            foreach (var passed in argument.Value.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                            {
                                locals.Add(passed.Local, invocation.Syntax.SpanStart, invocation);
                            }
                        }
                        break;
                }
            }
            return (locals, assertions.ToArray());
        }

        /// <summary>
        /// Returns the action that looks for a test that exercises more than one method (Eager Test). For each assertion it takes
        /// the arguments that hold what is checked (actual, value, condition, collection, the action of ThrowsException, and both
        /// the subset and the superset of IsSubsetOf and IsNotSubsetOf) and collects the methods under test in them, directly or
        /// through the locals they refer to (see <see cref="CollectMethodsUnderTest"/>). Only an assertion that has such an argument
        /// counts: Fail and Inconclusive check nothing and have none. A test with at most one assertion that counts is not looked
        /// at. Methods are compared by their containing type and name, so the overloads of a method, and the instantiations of a
        /// generic one, count as one. If more than one remains, it reports at the test method, with the test method and then all
        /// the assertions as additional locations.
        /// </summary>
        internal static Action<OperationBlockAnalysisContext> AnalyzeMethodBody(HashSet<IMethodSymbol> relevantAssertions)
        {
            return (context) =>
            {
                var blockOperation = TestUtils.GetBlockOperation(context);
                if (blockOperation is null) { return; }
                (var locals, var assertions) = Scan(blockOperation, relevantAssertions);

                if (assertions.Count(a => GetAssertionValueArguments(a).Any()) <= 1) { return; }

                var testClass = context.OwningSymbol.ContainingType;
                Func<IMethodSymbol, bool> canBeUnderTest = method => CanBeUnderTest(method, testClass, relevantAssertions);
                var methods = new List<IMethodSymbol>();
                var visited = new HashSet<IOperation>();
                foreach (var argValue in assertions.SelectMany(GetAssertionValueArguments))
                {
                    CollectMethodsUnderTest(argValue, canBeUnderTest, locals, visited, methods);
                }

                var methodNames = DistinctMethodNames(methods);

                if (methodNames.Count > 1)
                {
                    var testLocation = context.OwningSymbol.Locations.First();

                    var secondaryLocations = new List<Location>(from o in assertions select o.Syntax.GetLocation());
                    secondaryLocations.Insert(0, testLocation);

                    var diagnostic = Diagnostic.Create(Rule, testLocation, secondaryLocations, properties: TestUtils.MethodNameProperty(context), context.OwningSymbol.Name, string.Join(", ", methodNames));
                    context.ReportDiagnostic(diagnostic);
                }
            };
        }

        /// <summary>
        /// The names of the methods, in the order they were found, once per containing type and name: the overloads of a method
        /// are one method, and so are the instantiations of a generic one.
        /// </summary>
        private static List<string> DistinctMethodNames(List<IMethodSymbol> methods)
        {
            var seen = new HashSet<string>();
            var names = new List<string>();
            foreach (var method in methods)
            {
                var key = (method.ContainingType?.OriginalDefinition.ToDisplayString() ?? "") + "." + method.Name;
                if (seen.Add(key)) { names.Add(method.Name); }
            }
            return names;
        }

        /// <summary>
        /// A call is a method under test unless it is the Add call that a collection initializer makes for each element, which is
        /// not a call written by the test, or it calls a method that cannot be one (see <see cref="CanBeUnderTest"/>).
        /// </summary>
        private static bool IsMethodUnderTest(IInvocationOperation invocation, Func<IMethodSymbol, bool> canBeUnderTest)
        {
            return !(invocation.Parent is IObjectOrCollectionInitializerOperation) && canBeUnderTest(invocation.TargetMethod);
        }

        /// <summary>
        /// Not a System method (System.IO, System.Linq, ... whichever assembly defines it), not an assertion (the exception that
        /// ThrowsException returns comes from the call in its action), and not a helper of the test: a method declared in the test
        /// class or in one of its base classes, a local function too.
        /// </summary>
        private static bool CanBeUnderTest(IMethodSymbol method, INamedTypeSymbol testClass, HashSet<IMethodSymbol> assertions)
        {
            if (TestUtils.IsSystemMethod(method) || TestUtils.MethodIsInList(method, assertions)) { return false; }

            for (var type = testClass; type != null; type = type.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(method.ContainingType?.OriginalDefinition, type.OriginalDefinition)) { return false; }
            }
            return true;
        }

        /// <summary>
        /// Adds the methods under test that the operation, the value an assertion checks, comes from. A method under test is the
        /// outermost call that produces the value: what it is called on and its arguments only prepare it, so in
        /// <c>c.Build().IsValid()</c> and in <c>c.Add(Make(2), 3)</c> the methods are IsValid and Add. A System method, an assertion,
        /// a helper of the test (see <see cref="CanBeUnderTest"/>) and the Add of a collection initializer are looked through
        /// instead: the calls in them count (the lambda of <c>items.All(i => c.Check(i))</c>, the start of <c>c.Run().ToString()</c>,
        /// the argument of <c>Round(c.Add(1, 2))</c> with a Round of the test class). What a helper calls in its own body is not seen.
        /// A method group (as in <c>Assert.ThrowsException&lt;E&gt;(c.Run)</c>) is the method it names, if that can be under test.
        /// A local is replaced by the values assigned to it before this place (the same for the locals in those values, and so
        /// on), each assignment looked at once; the declarations of a lambda body are not looked at, only what refers to them.
        /// </summary>
        private static void CollectMethodsUnderTest(IOperation operation, Func<IMethodSymbol, bool> canBeUnderTest, LocalValues locals, HashSet<IOperation> visited, List<IMethodSymbol> methods)
        {
            switch (operation)
            {
                case IInvocationOperation invocation when IsMethodUnderTest(invocation, canBeUnderTest):
                    methods.Add(invocation.TargetMethod);
                    return;

                case IMethodReferenceOperation reference:
                    if (canBeUnderTest(reference.Method)) { methods.Add(reference.Method); }
                    return;

                case ILocalReferenceOperation local:
                    foreach (var value in locals.ValuesBefore(local.Local, local.Syntax.SpanStart))
                    {
                        if (visited.Add(value)) { CollectMethodsUnderTest(value, canBeUnderTest, locals, visited, methods); }
                    }
                    return;

                case IVariableDeclarationGroupOperation _:
                    return;
            }

            foreach (var child in operation.ChildOperations)
            {
                CollectMethodsUnderTest(child, canBeUnderTest, locals, visited, methods);
            }
        }

        /// <summary>
        /// The arguments holding what is checked, those whose parameter is named in ParamNames: two for the subset assertions,
        /// none for Fail and Inconclusive, one for the others.
        /// </summary>
        private static IEnumerable<IOperation> GetAssertionValueArguments(IInvocationOperation assertion)
        {
            return assertion.Arguments
                .Where(argument => argument.Parameter != null && ParamNames.Contains(argument.Parameter.Name))
                .Select(argument => argument.Value);
        }


    }
}