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
        /// <c>1 &gt; 2</c> or a <c>const</c> field, as the compiler evaluates it. For the <c>bool?</c> overloads a null condition fails
        /// too (<c>IsTrue(null)</c> and <c>IsFalse(null)</c>), and so does a constant under a conversion (<c>(bool?)false</c>, which
        /// the compiler does not make a constant itself). The argument is found by its parameter, so it does not matter where it is
        /// written (<c>message: "x", condition: true</c>). The message shows the invocation text on one line
        /// (<see cref="TestUtils.OneLine"/>).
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

                //the value the compiler computes for the condition, if it is a constant: a bool, or null for a bool? (null is neither true
                //nor false). (bool?)false is no constant for the compiler, so the conversions are looked through to the constant (not
                //the ones that call a user-defined operator: what that does with the constant is not known).
                var value = condition.Value;
                var constant = value.ConstantValue;
                while (!constant.HasValue && value is IConversionOperation conversion && conversion.OperatorMethod == null)
                {
                    value = conversion.Operand;
                    constant = value.ConstantValue;
                }
                if (!constant.HasValue) { return; }

                var expectsTrue = targetMethod.Name == "IsTrue";
                var fails = constant.Value is bool conditionValue ? conditionValue != expectsTrue : constant.Value == null;
                if (fails)
                {
                    var diagnosticExpected = Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), TestUtils.OneLine(invocation.Syntax));
                    context.ReportDiagnostic(diagnosticExpected);
                }
            };
        }
    }
}
