using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;


namespace TestSmells.Compendium.SleepyTest
{
    public class SleepyTestAnalyzer
    {
        public const string DiagnosticId = "SleepyTest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);



        /// <summary>
        /// The methods that make a test wait for a fixed amount of time: the overloads of <c>Thread.Sleep</c> and of <c>Task.Delay</c>.
        /// The <c>Task.Delay</c> overloads that take a <c>TimeProvider</c> are left out, because with a fake clock they do not wait for
        /// real. What waits for a condition or an event (<c>SpinWait.SpinUntil</c>, <c>WaitOne(timeout)</c>, <c>Task.Wait(timeout)</c>)
        /// is not a sleep either: it returns as soon as the condition holds. <c>Thread</c> and <c>Task</c> are looked up by all their
        /// definitions, because a type can be defined in more than one assembly (a project that references an old contract package next
        /// to the framework), and then <c>GetTypeByMetadataName</c> gives null. A type that is missing only leaves out its own method.
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantMethods(Compilation compilation)
        {
            var methods = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            foreach (var thread in compilation.GetTypesByMetadataName("System.Threading.Thread"))
            {
                methods.UnionWith(thread.GetMembers("Sleep").OfType<IMethodSymbol>());
            }
            foreach (var task in compilation.GetTypesByMetadataName("System.Threading.Tasks.Task"))
            {
                methods.UnionWith(task.GetMembers("Delay").OfType<IMethodSymbol>()
                    .Where(delay => !delay.Parameters.Any(parameter => IsTimeProvider(parameter.Type))));
            }
            return methods;
        }

        private static bool IsTimeProvider(ITypeSymbol type) =>
            type.Name == "TimeProvider" && type.ContainingNamespace?.ToDisplayString() == "System";

        /// <summary>
        /// Returns an action for the calls and method references of a test method. It reports every call to one of the methods in
        /// <paramref name="waits"/> (see <see cref="RelevantMethods"/>), and every use of a helper that makes such a call, itself or
        /// through other helpers (see <see cref="WaitInHelper"/>): then the report is in the test, at the helper. The message
        /// arguments are the test method and the wait, for instance "Thread.Sleep", or "Thread.Sleep through 'Pause'".
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeOperation(HashSet<IMethodSymbol> waits, ConcurrentDictionary<IMethodSymbol, MethodFacts> methodFacts)
        {
            return (OperationAnalysisContext context) =>
            {
                var used = UsedMethod(context.Operation);
                if (used is null) { return; }

                string wait;
                if (context.Operation is IInvocationOperation && TestUtils.MethodIsInList(used, waits))
                {
                    wait = Name(used);
                }
                else
                {
                    var testClass = context.ContainingSymbol.ContainingType;
                    var inHelper = WaitInHelper(used, testClass, context.Compilation, waits, methodFacts);
                    if (inHelper is null) { return; }
                    wait = $"{Name(inHelper)} through '{used.Name}'";
                }

                context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context),
                    context.ContainingSymbol.Name, wait));
            };
        }

        private static string Name(IMethodSymbol wait) => wait.ContainingType.Name + "." + wait.Name;

        // The method that an operation calls or passes on, or null
        private static IMethodSymbol UsedMethod(IOperation operation)
        {
            switch (operation)
            {
                case IInvocationOperation invocation: return invocation.TargetMethod;
                case IMethodReferenceOperation reference: return reference.Method;
                default: return null;
            }
        }

        /// <summary>
        /// A helper of a test is a method with code of its class or of a base class of it. A local function is not: its body is part
        /// of the method that declares it, and is looked at there.
        /// </summary>
        private static bool IsHelper(IMethodSymbol method, INamedTypeSymbol testClass)
        {
            if (method.MethodKind == MethodKind.LocalFunction || method.DeclaringSyntaxReferences.Length == 0) { return false; }

            for (var type = testClass; type != null; type = type.BaseType)
            {
                if (TestUtils.SymbolEquals(method.ContainingType.OriginalDefinition, type.OriginalDefinition)) { return true; }
            }
            return false;
        }

        /// <summary>
        /// The wait that a helper of the test class makes, itself or through the other helpers that it uses, the nearest one first;
        /// null if the method is not a helper or does not wait.
        /// </summary>
        private static IMethodSymbol WaitInHelper(IMethodSymbol method, INamedTypeSymbol testClass, Compilation compilation,
            HashSet<IMethodSymbol> waits, ConcurrentDictionary<IMethodSymbol, MethodFacts> methodFacts)
        {
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            var pending = new Queue<IMethodSymbol>();
            pending.Enqueue(method);
            while (pending.Count > 0)
            {
                var helper = pending.Dequeue().OriginalDefinition;
                if (!IsHelper(helper, testClass) || !seen.Add(helper)) { continue; }

                var facts = methodFacts.GetOrAdd(helper, key => MethodFacts.Read(compilation, key, waits));
                if (facts.Wait != null) { return facts.Wait; }
                foreach (var used in facts.Uses) { pending.Enqueue(used); }
            }
            return null;
        }

        /// <summary>What the code of a method says: the first wait that it calls, and the other methods that it calls or passes on.</summary>
        internal sealed class MethodFacts
        {
            public IMethodSymbol Wait { get; private set; }
            public List<IMethodSymbol> Uses { get; } = new List<IMethodSymbol>();

            public static MethodFacts Read(Compilation compilation, IMethodSymbol method, HashSet<IMethodSymbol> waits)
            {
                var facts = new MethodFacts();
                // The code of a partial method is in its implementation part
                foreach (var reference in (method.PartialImplementationPart ?? method).DeclaringSyntaxReferences)
                {
                    var node = reference.GetSyntax();
                    // A base class in another project of the solution has code that this compilation cannot read
                    if (!compilation.ContainsSyntaxTree(node.SyntaxTree)) { continue; }
                    var body = compilation.GetSemanticModel(node.SyntaxTree).GetOperation(node);
                    if (body is null) { continue; }

                    foreach (var operation in body.DescendantsAndSelf())
                    {
                        var used = UsedMethod(operation);
                        if (used is null) { continue; }

                        if (operation is IInvocationOperation && TestUtils.MethodIsInList(used, waits)) { facts.Wait = facts.Wait ?? used; }
                        else { facts.Uses.Add(used); }
                    }
                }
                return facts;
            }
        }
    }
}
