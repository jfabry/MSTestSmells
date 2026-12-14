using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;


namespace TestSmells.Compendium.ObviousFail
{
    public class ObviousFailAnalyzer
    {
        public const string DiagnosticId = "ObviousFail";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);

        private static readonly string[] SmellSpecificAssertionMethodNames = { "IsTrue", "IsFalse" };

        /// <summary>
        /// The IsTrue and IsFalse overloads.
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }

        /// <summary>
        /// Returns an action that reports <c>Assert.IsTrue(false)</c> and <c>Assert.IsFalse(true)</c>: an assertion whose
        /// <c>condition</c> argument is a constant expression with the value that makes it fail: a literal, but also <c>!true</c>,
        /// <c>1 &gt; 2</c> or a <c>const</c> field, as the compiler evaluates it. The argument is found by its parameter, so it does
        /// not matter where it is written (<c>message: "x", condition: true</c>). The message shows the invocation text, with tabs
        /// replaced by four spaces.
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeAssertions(HashSet<IMethodSymbol> assertionMethods)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                var targetMethod = invocation.TargetMethod;

                if (!TestUtils.MethodIsInList(targetMethod, assertionMethods)) { return; }

                var condition = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Name == "condition");
                if (condition == null) { return; }

                //the value the compiler computes for the condition, if it is a constant (null for a null bool?, which is no bool)
                var constant = condition.Value.ConstantValue;
                if (!constant.HasValue || !(constant.Value is bool conditionValue)) { return; }

                if ((targetMethod.Name == "IsTrue" && !conditionValue) || (targetMethod.Name == "IsFalse" && conditionValue))
                {
                    var diagnosticExpected = Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), invocation.Syntax.ToString().Replace("\t", "    "));
                    context.ReportDiagnostic(diagnosticExpected);
                }
            };
        }
    }
}
