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
        /// Returns an action that reports every call to one of the methods in <paramref name="waits"/> (see <see cref="RelevantMethods"/>).
        /// The message arguments are the test method and the wait, for instance "Thread.Sleep".
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeInvocation(HashSet<IMethodSymbol> waits)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                var calledMethod = invocation.TargetMethod;
                if (TestUtils.MethodIsInList(calledMethod, waits))
                {
                    var diagnostic = Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context),
                        context.ContainingSymbol.Name, calledMethod.ContainingType.Name + "." + calledMethod.Name);
                    context.ReportDiagnostic(diagnostic);
                }
            };
        }
    }
}
