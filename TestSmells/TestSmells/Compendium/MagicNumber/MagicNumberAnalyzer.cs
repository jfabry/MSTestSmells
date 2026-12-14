using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;


namespace TestSmells.Compendium.MagicNumber
{
    public class MagicNumberAnalyzer
    {
        public const string DiagnosticId = "MagicNumber";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        private static readonly string[] SmellSpecificAssertionMethodNames = { "AreEqual", "AreNotEqual" };

        private static readonly string[] ComparedParameterNames = { "expected", "notExpected", "actual" };

        /// <summary>
        /// The AreEqual and AreNotEqual overloads (of Assert and CollectionAssert).
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }

        /// <summary>
        /// Returns an action that, for a call to AreEqual or AreNotEqual, reports the compared arguments (expected or notExpected,
        /// and actual) that are a numeric literal (see ArgumentIsNumericLiteral). The arguments are found by their parameter, so it
        /// does not matter where they are written. The report is at the argument as written (with its name, if it has one), and its
        /// text is the message argument.
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeInvocation(HashSet<IMethodSymbol> assertionMethods)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                var targetMethod = invocation.TargetMethod;

                if (!TestUtils.MethodIsInList(targetMethod, assertionMethods)) { return; }

                foreach (var argument in invocation.Arguments)
                {
                    if (!ComparedParameterNames.Contains(argument.Parameter?.Name)) { continue; }
                    if (!ArgumentIsNumericLiteral(argument)) { continue; }

                    //the argument as written: its syntax is not always the ArgumentSyntax (a parenthesized argument gives the inner expression)
                    var argumentSyntax = argument.Syntax.AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault();
                    if (argumentSyntax is null) { continue; }

                    var diagnostic = Diagnostic.Create(Rule, argumentSyntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), targetMethod.Name, argumentSyntax.ToString());
                    context.ReportDiagnostic(diagnostic);
                }
            };


        }

        /// <summary>
        /// True if the argument is a numeric literal, however it is dressed: under any number of casts (also the implicit
        /// conversion to the parameter type), parentheses, or a unary minus or plus (so <c>-1</c> counts). A character, string,
        /// boolean or null literal does not count, nor does anything that is not a literal, such as a constant.
        /// </summary>
        private static bool ArgumentIsNumericLiteral(IArgumentOperation argument)
        {
            var value = argument.Value;
            while (true)
            {
                if (value is IConversionOperation conversion) { value = conversion.Operand; }
                else if (value is IParenthesizedOperation parenthesized) { value = parenthesized.Operand; }
                else if (value is IUnaryOperation unary && (unary.OperatorKind == UnaryOperatorKind.Minus || unary.OperatorKind == UnaryOperatorKind.Plus)) { value = unary.Operand; }
                else { break; }
            }
            return value is ILiteralOperation && value.Syntax.IsKind(SyntaxKind.NumericLiteralExpression);
        }
    }
}
