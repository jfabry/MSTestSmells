using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

namespace TestSmells.Compendium.RedundantAssertion
{
    public class RedundantAssertionAnalyzer
    {
        public const string DiagnosticId = "RedundantAssertion";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);

        private static readonly string[] SmellSpecificAssertionMethodNames = {
            //Assert
            "AreEqual",//expected, actual
            "AreNotEqual",//notExpected, actual
            "AreNotSame",//notExpected, actual
            "AreSame",//expected, actual
            "IsTrue",//condition
            "IsFalse",//condition
            "IsNull",//value
            //CollectionAssert
            "AreEqual",//expected, actual
            "AreEquivalent",//expected, actual
            "AreNotEqual",//notExpected, actual
            "AreNotEquivalent",//expected, actual
            "IsNotSubsetOf",//subset, superset
            "IsSubsetOf",//subset, superset
            //StringAssert
            "Contains",//value, substring
            "EndsWith",//value, substring
            "StartsWith",//value, substring
        };

        private static readonly string[] ArgNames =
            {
            "expected",
            "actual",
            "notExpected",
            "subset",
            "superset",
            "value",
            "substring"
        };

        // What the message says about the arguments (its {2})
        private const string IdenticalArguments = "identical arguments";
        private const string ConstantThatPasses = "a constant that always passes";

        /// <summary>
        /// The assertions that compare two values: AreEqual, AreNotEqual, AreSame, AreNotSame, AreEquivalent, AreNotEquivalent,
        /// IsSubsetOf, IsNotSubsetOf, Contains, StartsWith and EndsWith, and the ones that check a constant: IsTrue, IsFalse and
        /// IsNull. <c>CollectionAssert.Contains</c> is matched too, but its parameters are not among the compared ones (ArgNames), so
        /// it is never reported.
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }


        /// <summary>
        /// Returns an action that reports an assertion whose outcome is known beforehand: a comparison whose two compared arguments
        /// (expected and actual, subset and superset, value and substring, ...) are the same value, such as <c>Assert.AreEqual(x, x)</c>
        /// (see <see cref="AreTheSameValue"/>); <c>IsTrue</c> or <c>IsFalse</c> with a constant condition that makes it pass
        /// (<c>IsTrue(true)</c>, <c>IsFalse(1 &gt; 2)</c>); and <c>IsNull</c> of a constant null. The opposite constants, that make the
        /// assertion fail, are ObviousFail's.
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeInvocations(HashSet<IMethodSymbol> assertionSymbols)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                var targetMethod = invocation.TargetMethod;
                if (!TestUtils.MethodIsInList(targetMethod, assertionSymbols)) { return; }

                string arguments;
                switch (targetMethod.Name)
                {
                    case "IsTrue":
                    case "IsFalse":
                        arguments = ConditionAlwaysPasses(invocation) ? ConstantThatPasses : null;
                        break;
                    case "IsNull":
                        arguments = ValueIsNullConstant(invocation) ? ConstantThatPasses : null;
                        break;
                    default:
                        arguments = AreTheSameValue(invocation) ? IdenticalArguments : null;
                        break;
                }

                if (arguments != null)
                {
                    var diagnostic = Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), context.ContainingSymbol.Name, targetMethod.Name, arguments);
                    context.ReportDiagnostic(diagnostic);
                }
            };
        }

        /// <summary>
        /// <c>IsTrue(true)</c>, <c>IsFalse(false)</c>: the <c>condition</c> is a constant (looking through the conversions of a
        /// <c>bool?</c>) that is what the assertion asks for.
        /// </summary>
        private static bool ConditionAlwaysPasses(IInvocationOperation invocation)
        {
            var condition = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Name == "condition");
            if (condition == null) { return false; }

            var constant = TestUtils.ConstantValueThroughConversions(condition.Value);
            return constant.HasValue && constant.Value is bool value && value == (invocation.TargetMethod.Name == "IsTrue");
        }

        /// <summary><c>IsNull(null)</c>: the <c>value</c> is a constant null.</summary>
        private static bool ValueIsNullConstant(IInvocationOperation invocation)
        {
            var value = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Name == "value");
            if (value == null) { return false; }

            var constant = TestUtils.ConstantValueThroughConversions(value.Value);
            return constant.HasValue && constant.Value == null;
        }

        /// <summary>
        /// The two compared arguments pass the same value: the same expression, as the code binds it (<see cref="OperationKey"/>:
        /// <c>f</c> is <c>this.f</c>, <c>x</c> is <c>(object)x</c>, <c>1</c> is <c>2 - 1</c>, argument names, whitespace, comments and
        /// parentheses do not matter), <b>and</b> evaluating it twice cannot give two things (<see cref="IsSideEffectFree"/>).
        /// </summary>
        private static bool AreTheSameValue(IInvocationOperation invocation)
        {
            var compared = invocation.Arguments.Where(arg => ArgNames.Contains(arg.Parameter?.Name)).ToArray();
            if (compared.Length != 2) { return false; }
            if (!IsSideEffectFree(compared[0].Value)) { return false; }

            var key = new OperationKey();
            return key.Of(compared[0].Value) == key.Of(compared[1].Value);
        }

        /// <summary>
        /// An expression that reads the same thing every time it is evaluated, and creates nothing: a constant, a local, a parameter, a
        /// field, <c>this</c>, <c>typeof</c>, <c>default</c>, an array element, and the built-in conversions and operators over those.
        /// Not a call (<c>Guid.NewGuid()</c>, <c>a.ToArray()</c>, <c>Fac.Create()</c>), an object or array creation (<c>new Pt(1, 2)</c>
        /// twice are two objects: the equality test), <c>i++</c>, an interpolated or concatenated string (a new string), a user-defined
        /// operator, or a property or indexer: a getter can run any code (<c>Singleton.Instance</c> twice is the test that it is always
        /// the same one), and a property is not told from a stored value.
        /// </summary>
        private static bool IsSideEffectFree(IOperation operation)
        {
            if (operation == null) { return true; }//no instance for a static member
            if (operation.ConstantValue.HasValue) { return true; }

            switch (operation)
            {
                case ILocalReferenceOperation _:
                case IParameterReferenceOperation _:
                case IInstanceReferenceOperation _:
                case ITypeOfOperation _:
                case IDefaultValueOperation _:
                    return true;
                case IFieldReferenceOperation field: return IsSideEffectFree(field.Instance);
                case IParenthesizedOperation parenthesized: return IsSideEffectFree(parenthesized.Operand);
                case IConversionOperation conversion: return conversion.OperatorMethod == null && IsSideEffectFree(conversion.Operand);
                case IUnaryOperation unary: return unary.OperatorMethod == null && IsSideEffectFree(unary.Operand);
                case IBinaryOperation binary:
                    return binary.OperatorMethod == null && binary.Type.SpecialType != SpecialType.System_String
                        && IsSideEffectFree(binary.LeftOperand) && IsSideEffectFree(binary.RightOperand);
                case IConditionalOperation conditional:
                    return IsSideEffectFree(conditional.Condition) && IsSideEffectFree(conditional.WhenTrue) && IsSideEffectFree(conditional.WhenFalse);
                case ICoalesceOperation coalesce: return IsSideEffectFree(coalesce.Value) && IsSideEffectFree(coalesce.WhenNull);
                case IArrayElementReferenceOperation element: return IsSideEffectFree(element.ArrayReference) && element.Indices.All(IsSideEffectFree);
                default: return false;
            }
        }    }
}
