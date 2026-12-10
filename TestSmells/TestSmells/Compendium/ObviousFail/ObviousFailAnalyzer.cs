using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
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
        internal static IMethodSymbol[] RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }

        /// <summary>
        /// Returns an action that reports <c>Assert.IsTrue(false)</c> and <c>Assert.IsFalse(true)</c>: an assertion whose
        /// <c>condition</c> argument is the literal that makes it fail. The argument is found by its parameter, so it does not matter
        /// where it is written (<c>message: "x", condition: true</c>), and parentheses around the literal are ignored. Only a literal
        /// counts, not a constant expression such as <c>!true</c> or a <c>const</c> field. The message shows the invocation text, with
        /// tabs replaced by four spaces.
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeAssertions(ISymbol[] assertionMethods)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                var targetMethod = invocation.TargetMethod;

                if (!TestUtils.MethodIsInList(targetMethod, assertionMethods)) { return; }

                var condition = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Name == "condition");
                if (condition == null) { return; }

                //the literal under any parentheses and implicit conversions (bool to bool?)
                var value = condition.Value;
                while (true)
                {
                    if (value is IParenthesizedOperation parenthesized) { value = parenthesized.Operand; }
                    else if (value is IConversionOperation conversion && conversion.IsImplicit) { value = conversion.Operand; }
                    else { break; }
                }
                if (!(value is ILiteralOperation literal) || !(literal.ConstantValue.Value is bool literalValue)) { return; }

                if ((targetMethod.Name == "IsTrue" && !literalValue) || (targetMethod.Name == "IsFalse" && literalValue))
                {
                    var diagnosticExpected = Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), invocation.Syntax.ToString().Replace("\t", "    "));
                    context.ReportDiagnostic(diagnosticExpected);
                }
            };
        }
    }
}
