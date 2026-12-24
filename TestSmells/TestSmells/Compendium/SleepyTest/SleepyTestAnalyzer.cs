using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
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
        /// through other helpers (see <see cref="HelperMethods"/>): then the report is in the test, at the helper. The message
        /// arguments are the test method and the wait, for instance "Thread.Sleep", or "Thread.Sleep through 'Pause'".
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeOperation(HashSet<IMethodSymbol> waits, HelperMethods helpers)
        {
            return (OperationAnalysisContext context) =>
            {
                var used = HelperMethods.UsedMethod(context.Operation);
                if (used is null) { return; }

                bool IsWait(IOperation operation) =>
                    operation is IInvocationOperation invocation && TestUtils.MethodIsInList(invocation.TargetMethod, waits);

                string wait;
                if (IsWait(context.Operation))
                {
                    wait = Name(used);
                }
                else
                {
                    var inHelper = helpers.Find(used, context.ContainingSymbol.ContainingType, IsWait);
                    if (inHelper is null) { return; }
                    wait = $"{Name(HelperMethods.UsedMethod(inHelper))} through '{used.Name}'";
                }

                context.ReportDiagnostic(Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context),
                    context.ContainingSymbol.Name, wait));
            };
        }

        private static string Name(IMethodSymbol wait) => wait.ContainingType.Name + "." + wait.Name;
    }
}
