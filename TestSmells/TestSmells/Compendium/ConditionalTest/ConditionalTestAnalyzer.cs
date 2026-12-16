using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Immutable;
using System.Linq;


namespace TestSmells.Compendium.ConditionalTest
{
    public class ConditionalTestAnalyzer
    {
        public const string DiagnosticId = "ConditionalTest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);

        /// <summary>
        /// Reports if statements and ?: expressions, loops other than foreach (also await foreach), and switch statements and
        /// switch expressions in the test method. An if / else if / else chain, or a chain of ?: expressions, is reported once, at its
        /// first if (or ?:).
        /// </summary>
        internal static void RegisterOperationActions(SymbolStartAnalysisContext symbolStartContext)
        {
            symbolStartContext.RegisterOperationAction(AnalyzeConditionalOperations("conditional"), OperationKind.Conditional);
            symbolStartContext.RegisterOperationAction(AnalyzeLoopOperations("loop"), OperationKind.Loop);
            symbolStartContext.RegisterOperationAction(ReportOperation("switch"), OperationKind.Switch, OperationKind.SwitchExpression);
        }
        /// <summary>
        /// Returns an action reporting a loop operation, but not foreach. controlType is the word used in the message.
        /// </summary>
        private static Action<OperationAnalysisContext> AnalyzeLoopOperations(string controlType)
        {
            return (context) =>
            {
                var loop = (ILoopOperation)context.Operation;
                if (loop.LoopKind == LoopKind.ForEach) return;

                var diagnostic = Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), context.ContainingSymbol.Name, controlType);
                context.ReportDiagnostic(diagnostic);
            };
        }
        /// <summary>
        /// Returns an action reporting an if statement or ?: expression, unless it is the else branch of another one (an "else if",
        /// or the second ?: of "a ? x : b ? y : z"): that is part of the first one, whose location already covers it.
        /// controlType is the word used in the message.
        /// </summary>
        private static Action<OperationAnalysisContext> AnalyzeConditionalOperations(string controlType)
        {
            var report = ReportOperation(controlType);
            return (context) =>
            {
                if (context.Operation.Parent is IConditionalOperation parent && parent.WhenFalse == context.Operation) { return; }

                report(context);
            };
        }
        /// <summary>
        /// Returns an action reporting the operation it is registered for. controlType is the word used in the message.
        /// </summary>
        private static Action<OperationAnalysisContext> ReportOperation(string controlType)
        {
            return (context) =>
            {
                var diagnostic = Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), context.ContainingSymbol.Name, controlType);
                context.ReportDiagnostic(diagnostic);
            };
        }
    }
}
