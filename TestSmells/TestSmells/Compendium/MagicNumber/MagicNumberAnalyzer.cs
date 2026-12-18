using Microsoft.CodeAnalysis;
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
        /// and actual) that are a number written out (see ArgumentIsNumber). The arguments are found by their parameter, so it
        /// does not matter where they are written. The report is at the expression of the argument (without its name, if it has
        /// one), and the text of the expression is the message argument.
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
                    if (!ArgumentIsNumber(argument)) { continue; }

                    //the argument as written: its syntax is not always the ArgumentSyntax (a parenthesized argument gives the inner expression)
                    var argumentSyntax = argument.Syntax.AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault();
                    if (argumentSyntax is null) { continue; }

                    var diagnostic = Diagnostic.Create(Rule, argumentSyntax.Expression.GetLocation(), properties: TestUtils.MethodNameProperty(context), targetMethod.Name, TestUtils.OneLine(argumentSyntax.Expression));
                    context.ReportDiagnostic(diagnostic);
                }
            };


        }

        /// <summary>
        /// True if the argument is a number written out: a numeric literal, or a constant expression made of numeric literals only
        /// (<c>5 * 2</c>, <c>~5</c>), however dressed: under any number of casts (also the implicit conversion to the parameter type),
        /// parentheses, unary minus or plus (so <c>-1</c> counts) and <c>checked</c>. The operators are the arithmetic, bitwise and
        /// shift ones. A character, string, boolean or null literal does not count, nor does a comparison, nor does an expression that
        /// has anything else in it, such as a constant, <c>sizeof</c> or a variable: that is a name for the number, or not a constant.
        /// </summary>
        private static bool ArgumentIsNumber(IArgumentOperation argument)
        {
            var value = argument.Value;
            while (value is IConversionOperation conversion) { value = conversion.Operand; }
            // The constant value leaves out what has a user-defined operator or conversion in the middle, which no code fix could extract
            return value.ConstantValue.HasValue && value.DescendantsAndSelf().All(IsPartOfNumber);
        }

        private static bool IsPartOfNumber(IOperation operation)
        {
            switch (operation)
            {
                // Not through the syntax: the literal of the smallest int (-2147483648) is a literal for the compiler, but its syntax is the minus
                case ILiteralOperation literal: return IsNumericValue(literal.ConstantValue.Value);
                case IConversionOperation _:
                case IParenthesizedOperation _:
                    return true;
                case IUnaryOperation unary:
                    return unary.OperatorKind == UnaryOperatorKind.Minus || unary.OperatorKind == UnaryOperatorKind.Plus || unary.OperatorKind == UnaryOperatorKind.BitwiseNegation;
                case IBinaryOperation binary:
                    switch (binary.OperatorKind)
                    {
                        case BinaryOperatorKind.Add:
                        case BinaryOperatorKind.Subtract:
                        case BinaryOperatorKind.Multiply:
                        case BinaryOperatorKind.Divide:
                        case BinaryOperatorKind.Remainder:
                        case BinaryOperatorKind.LeftShift:
                        case BinaryOperatorKind.RightShift:
                        case BinaryOperatorKind.UnsignedRightShift:
                        case BinaryOperatorKind.And:
                        case BinaryOperatorKind.Or:
                        case BinaryOperatorKind.ExclusiveOr:
                            return true;
                        default:
                            return false;
                    }
                default:
                    return false;
            }
        }

        private static bool IsNumericValue(object value)
        {
            return value is sbyte || value is byte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong
                || value is float || value is double || value is decimal;
        }
    }
}
