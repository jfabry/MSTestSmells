using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;


namespace TestSmells.Compendium.MagicNumber
{
    public class MagicNumberAnalyzer
    {
        public const string DiagnosticId = "MagicNumber";

        /// <summary>The diagnostic property with the name that the code fix proposes for the constant (see ConstantName).</summary>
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
                        foreach (var (number, comparedWith) in ComparedNumbers(argument.Value, null))
                        {
                            Report(context, targetMethod, number.Syntax, ConstantName("expected", comparedWith));
                        }
                    }
                    else if (CheckedParameterNames.Contains(parameterName) && IsMagicNumber(argument.Value))
                    {
                        //the argument as written: its syntax is not always the ArgumentSyntax (a parenthesized argument gives the inner expression)
                        var argumentSyntax = argument.Syntax.AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault();
                        if (argumentSyntax is null) { continue; }

                        Report(context, targetMethod, argumentSyntax.Expression, ConstantName(parameterName, OtherSide(invocation, parameterName)));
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
        /// What AreEqual and AreNotEqual compare the argument of a parameter with: the argument on the other side. Null for any other
        /// parameter, such as a delta.
        /// </summary>
        private static IOperation OtherSide(IInvocationOperation invocation, string parameterName)
        {
            var isExpected = parameterName == "expected" || parameterName == "notExpected";
            if (!isExpected && parameterName != "actual") { return null; }

            return invocation.Arguments.FirstOrDefault(argument => isExpected
                ? argument.Parameter?.Name == "actual"
                : argument.Parameter?.Name == "expected" || argument.Parameter?.Name == "notExpected")?.Value;
        }

        /// <summary>
        /// The name proposed for the constant: the prefix (what the number is to the assertion, such as "expected") followed by the
        /// name of what the number is compared with (<c>expectedTotal</c> for <c>cart.Total()</c>), or the prefix alone when there is
        /// no such name. Of a name, a leading "Get", "actual" or "expected" and a trailing "Async" are left out.
        /// </summary>
        private static string ConstantName(string prefix, IOperation comparedWith)
        {
            var name = (LastName(comparedWith?.Syntax) ?? "").TrimStart('_');
            name = Regex.Replace(name, @"^[Gg]et(?=\p{Lu})|Async$", "");
            name = Regex.Replace(name, @"^([Aa]ctual|[Ee]xpected)(?!\p{Ll})", "").TrimStart('_');
            return name.Length == 0 ? prefix : prefix + char.ToUpperInvariant(name[0]) + name.Substring(1);
        }

        /// <summary>The last name in an expression, such as Total in <c>cart.Total()</c>, or null if it has none.</summary>
        private static string LastName(SyntaxNode node)
        {
            switch (node)
            {
                case SimpleNameSyntax name: return name.Identifier.ValueText;
                case MemberAccessExpressionSyntax access: return LastName(access.Name);
                case MemberBindingExpressionSyntax binding: return LastName(binding.Name);
                case ConditionalAccessExpressionSyntax conditional: return LastName(conditional.WhenNotNull);
                case InvocationExpressionSyntax call: return LastName(call.Expression);
                case ElementAccessExpressionSyntax element: return LastName(element.Expression);
                case CastExpressionSyntax cast: return LastName(cast.Expression);
                case ParenthesizedExpressionSyntax parenthesized: return LastName(parenthesized.Expression);
                case AwaitExpressionSyntax awaited: return LastName(awaited.Expression);
                case PostfixUnaryExpressionSyntax postfix: return LastName(postfix.Operand);
                default: return null;
            }
        }

        /// <summary>
        /// The numbers written out that a condition, or a part of it, compares something with, each with what it is compared with
        /// (null if that is not one expression). Compared are the sides of a comparison (also <c>is</c> with a pattern) and what is
        /// given to a method called Equals or Contains. Comparisons that are combined or negated are looked through. A number that
        /// only takes part in a calculation, or that is an index or the input of another method, is not one of them.
        /// </summary>
        private static IEnumerable<(IOperation Number, IOperation ComparedWith)> ComparedNumbers(IOperation operation, IOperation comparedWith)
        {
            return IsMagicNumber(operation)
                ? new[] { (operation, comparedWith) }
                : ComparedValues(operation, comparedWith).SelectMany(part => ComparedNumbers(part.Value, part.ComparedWith));
        }

        /// <summary>
        /// The parts of an operation in which ComparedNumbers goes on looking, each with what it is compared with: given for the
        /// operation as a whole, or found in it.
        /// </summary>
        private static IEnumerable<(IOperation Value, IOperation ComparedWith)> ComparedValues(IOperation operation, IOperation comparedWith)
        {
            switch (operation)
            {
                case IConversionOperation conversion:
                    return new[] { (conversion.Operand, comparedWith) };
                case IUnaryOperation unary when unary.OperatorKind == UnaryOperatorKind.Not:
                    return new[] { (unary.Operand, (IOperation)null) };
                case IBinaryOperation binary when IsComparisonOrLogic(binary):
                    // For && and the like the other side is not something to take a name from, and neither has a number as a side
                    return new[] { (binary.LeftOperand, binary.RightOperand), (binary.RightOperand, binary.LeftOperand) };
                case IConditionalOperation conditional:
                    return new[] { (conditional.Condition, null), (conditional.WhenTrue, comparedWith), (conditional.WhenFalse, comparedWith) };
                case ICoalesceOperation coalesce:
                    return new[] { (coalesce.Value, comparedWith), (coalesce.WhenNull, comparedWith) };
                case IIsPatternOperation isPattern:
                    return new[] { (isPattern.Value, null), ((IOperation)isPattern.Pattern, isPattern.Value) };
                case IConstantPatternOperation constantPattern:
                    return new[] { (constantPattern.Value, comparedWith) };
                case IRelationalPatternOperation relationalPattern:
                    return new[] { (relationalPattern.Value, comparedWith) };
                case INegatedPatternOperation negatedPattern:
                    return new[] { ((IOperation)negatedPattern.Pattern, comparedWith) };
                case IBinaryPatternOperation binaryPattern:
                    return new[] { ((IOperation)binaryPattern.LeftPattern, comparedWith), (binaryPattern.RightPattern, comparedWith) };
                case IRecursivePatternOperation recursivePattern:
                    return recursivePattern.PropertySubpatterns.Select(subpattern => ((IOperation)subpattern.Pattern, subpattern.Member))
                        .Concat(recursivePattern.DeconstructionSubpatterns.Select(pattern => ((IOperation)pattern, (IOperation)null)));
                case IInvocationOperation call when call.TargetMethod.Name == "Equals":
                    var values = call.Arguments.Select(argument => argument.Value).ToList();
                    if (call.Instance != null) { values.Add(call.Instance); }
                    return values.Select(value => (value, values.FirstOrDefault(other => other != value)));
                case IInvocationOperation call when call.TargetMethod.Name == "Contains":
                    return call.Arguments.Select(argument => (argument.Value, (IOperation)null));
                default:
                    return Enumerable.Empty<(IOperation, IOperation)>();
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
