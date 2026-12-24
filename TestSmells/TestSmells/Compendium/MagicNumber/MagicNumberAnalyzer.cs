using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;


namespace TestSmells.Compendium.MagicNumber
{
    public class MagicNumberAnalyzer
    {
        public const string DiagnosticId = "MagicNumber";

        /// <summary>
        /// The diagnostic property with the name that the code fix gives to the constant: the name of the parameter that the number
        /// is passed as, or "expected" for a number in a condition.
        /// </summary>
        public const string ConstantNameProperty = "ConstantName";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        private static readonly string[] SmellSpecificAssertionMethodNames = { "AreEqual", "AreNotEqual", "Contains", "DoesNotContain", "IsTrue", "IsFalse" };

        // The parameters that take a value to check: element is the one of CollectionAssert.Contains and DoesNotContain
        private static readonly string[] CheckedParameterNames = { "expected", "notExpected", "actual", "delta", "element" };

        // The parameter of IsTrue and IsFalse, in which the numbers that are compared are looked for
        private const string ConditionParameterName = "condition";

        /// <summary>
        /// The overloads of AreEqual, AreNotEqual, Contains, DoesNotContain, IsTrue and IsFalse (of Assert, StringAssert and
        /// CollectionAssert).
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }

        /// <summary>
        /// Returns an action that, for a call to one of those assertions, reports the numbers written out (see IsMagicNumber) that it
        /// checks: an argument for one of the CheckedParameterNames, or a number that the condition compares with (see
        /// ComparedNumbers). The arguments are found by their parameter, so it does not matter where they are written. The report is
        /// at the expression of the number (for an argument, without its name, if it has one), and the text of the expression is the
        /// message argument.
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
                    var parameterName = argument.Parameter?.Name;
                    if (parameterName == ConditionParameterName)
                    {
                        foreach (var number in ComparedNumbers(argument.Value))
                        {
                            Report(context, targetMethod, number.Syntax, "expected");
                        }
                    }
                    else if (CheckedParameterNames.Contains(parameterName) && IsMagicNumber(argument.Value))
                    {
                        //the argument as written: its syntax is not always the ArgumentSyntax (a parenthesized argument gives the inner expression)
                        var argumentSyntax = argument.Syntax.AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault();
                        if (argumentSyntax is null) { continue; }

                        Report(context, targetMethod, argumentSyntax.Expression, parameterName);
                    }
                }
            };


        }

        private static void Report(OperationAnalysisContext context, IMethodSymbol assertion, SyntaxNode number, string constantName)
        {
            var properties = TestUtils.MethodNameProperty(context).Add(ConstantNameProperty, constantName);
            context.ReportDiagnostic(Diagnostic.Create(Rule, number.GetLocation(), properties: properties, assertion.Name, TestUtils.OneLine(number)));
        }

        /// <summary>
        /// The numbers written out that a condition, or a part of it, compares something with: the sides of a comparison (also
        /// <c>is</c> with a pattern) and what is given to a method called Equals or Contains. Comparisons that are combined or negated
        /// are looked through. A number that only takes part in a calculation, or that is an index or the input of another method, is
        /// not one of them.
        /// </summary>
        private static IEnumerable<IOperation> ComparedNumbers(IOperation operation)
        {
            return IsMagicNumber(operation) ? new[] { operation } : ComparedValues(operation).SelectMany(ComparedNumbers);
        }

        /// <summary>The parts of an operation in which ComparedNumbers goes on looking.</summary>
        private static IEnumerable<IOperation> ComparedValues(IOperation operation)
        {
            switch (operation)
            {
                case IConversionOperation conversion:
                    return new[] { conversion.Operand };
                case IUnaryOperation unary when unary.OperatorKind == UnaryOperatorKind.Not:
                    return new[] { unary.Operand };
                case IBinaryOperation binary when IsComparisonOrLogic(binary):
                    return new[] { binary.LeftOperand, binary.RightOperand };
                case IConditionalOperation conditional:
                    return new[] { conditional.Condition, conditional.WhenTrue, conditional.WhenFalse };
                case ICoalesceOperation coalesce:
                    return new[] { coalesce.Value, coalesce.WhenNull };
                case IIsPatternOperation isPattern:
                    return new[] { isPattern.Value, isPattern.Pattern };
                case IConstantPatternOperation constantPattern:
                    return new[] { constantPattern.Value };
                case IRelationalPatternOperation relationalPattern:
                    return new[] { relationalPattern.Value };
                case INegatedPatternOperation negatedPattern:
                    return new[] { negatedPattern.Pattern };
                case IBinaryPatternOperation binaryPattern:
                    return new[] { binaryPattern.LeftPattern, binaryPattern.RightPattern };
                case IRecursivePatternOperation recursivePattern:
                    return recursivePattern.PropertySubpatterns.Select(subpattern => (IOperation)subpattern.Pattern).Concat(recursivePattern.DeconstructionSubpatterns);
                case IInvocationOperation call when call.TargetMethod.Name == "Equals":
                    var values = call.Arguments.Select(argument => argument.Value);
                    return call.Instance is null ? values : values.Concat(new[] { call.Instance });
                case IInvocationOperation call when call.TargetMethod.Name == "Contains":
                    return call.Arguments.Select(argument => argument.Value);
                default:
                    return Enumerable.Empty<IOperation>();
            }
        }

        private static bool IsComparisonOrLogic(IBinaryOperation binary)
        {
            switch (binary.OperatorKind)
            {
                case BinaryOperatorKind.Equals:
                case BinaryOperatorKind.NotEquals:
                case BinaryOperatorKind.LessThan:
                case BinaryOperatorKind.LessThanOrEqual:
                case BinaryOperatorKind.GreaterThan:
                case BinaryOperatorKind.GreaterThanOrEqual:
                case BinaryOperatorKind.ConditionalAnd:
                case BinaryOperatorKind.ConditionalOr:
                    return true;
                case BinaryOperatorKind.And:
                case BinaryOperatorKind.Or:
                case BinaryOperatorKind.ExclusiveOr:
                    // On numbers these calculate, on booleans they combine comparisons
                    return binary.Type?.SpecialType == SpecialType.System_Boolean;
                default:
                    return false;
            }
        }

        /// <summary>
        /// True if the value is a number written out that is not zero: a numeric literal, or a constant expression made of numeric
        /// literals only (<c>5 * 2</c>, <c>~5</c>), however dressed: under any number of casts (also the implicit conversion to the
        /// parameter type), parentheses, unary minus or plus (so <c>-1</c> counts) and <c>checked</c>. The operators are the
        /// arithmetic, bitwise and shift ones. A character, string, boolean or null literal does not count, nor does a comparison, nor
        /// does an expression that has anything else in it, such as a constant, <c>sizeof</c> or a variable: that is a name for the
        /// number, or not a constant. Zero, of any numeric type, is not a magic number.
        /// </summary>
        private static bool IsMagicNumber(IOperation value)
        {
            while (value is IConversionOperation conversion) { value = conversion.Operand; }
            // The constant value leaves out what has a user-defined operator or conversion in the middle, which no code fix could extract
            return value.ConstantValue.HasValue && value.DescendantsAndSelf().All(IsPartOfNumber)
                && Convert.ToDouble(value.ConstantValue.Value, CultureInfo.InvariantCulture) != 0;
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
