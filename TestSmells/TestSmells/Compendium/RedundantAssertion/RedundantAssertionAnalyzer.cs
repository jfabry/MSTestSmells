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

        // The assertions that pass when they are given the same value twice (see ComparisonAlwaysPasses for the cases where they do not).
        // The ones that fail then (AreNotEqual, AreNotEquivalent and IsNotSubsetOf) are ObviousFail's, and so are AreSame of a value of a
        // value type and AreNotSame of anything else.
        private static readonly string[] SmellSpecificAssertionMethodNames = {
            //Assert
            "AreEqual",//expected, actual
            "AreNotSame",//notExpected, actual
            "AreSame",//expected, actual
            "IsTrue",//condition
            "IsFalse",//condition
            "IsNull",//value
            //CollectionAssert
            "AreEqual",//expected, actual
            "AreEquivalent",//expected, actual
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
        /// The assertions that pass when they compare a value with itself: AreEqual, AreSame, AreNotSame, AreEquivalent, IsSubsetOf,
        /// Contains, StartsWith and EndsWith, and the ones that check a constant: IsTrue, IsFalse and IsNull.
        /// <c>CollectionAssert.Contains</c> is matched too, but its parameters are not among the compared ones (ArgNames), so it is
        /// never reported.
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }


        /// <summary>
        /// Returns an action that reports an assertion that can only pass: a comparison whose two compared arguments (expected and
        /// actual, subset and superset, value and substring) are the same value, such as <c>Assert.AreEqual(x, x)</c>
        /// (see <see cref="TestUtils.ComparedArgumentsAreTheSameValue"/>); <c>IsTrue</c> or <c>IsFalse</c> with a constant condition
        /// that makes it pass (<c>IsTrue(true)</c>, <c>IsFalse(1 &gt; 2)</c>); and <c>IsNull</c> of a constant null. Some of what can
        /// only fail is ObviousFail's: the opposite constants, and the comparisons that want two different values
        /// (<c>AreNotEqual(x, x)</c>); the rest (<c>AreEqual(1, 2)</c>, <c>IsNull("x")</c>) is nobody's.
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
                        arguments = ComparisonAlwaysPasses(invocation) ? IdenticalArguments : null;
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

        /// <summary>
        /// The two compared arguments are the same value (<see cref="TestUtils.ComparedArgumentsAreTheSameValue"/>) and that makes the
        /// assertion pass, which is not so for every comparison:
        /// <c>AreSame(o, o)</c> passes for a reference, but each argument of a value type is boxed into a new object, so <c>AreSame(i, i)</c>
        /// fails (ObviousFail's) and it is <c>AreNotSame(i, i)</c> that passes; a <c>Nullable</c> or an unconstrained type parameter can
        /// be either (a null <c>int?</c> boxes to null, which is the same reference as null), so neither is reported.
        /// <c>StringAssert.Contains</c>, <c>StartsWith</c>, <c>EndsWith</c> and <c>CollectionAssert.IsSubsetOf</c> fail for a null value
        /// (checked on MSTest 3.1.1; <c>AreEqual</c> and <c>AreEquivalent</c> of two nulls pass), so a constant null is not reported either (a
        /// variable that happens to be null is not seen).
        /// </summary>
        private static bool ComparisonAlwaysPasses(IInvocationOperation invocation)
        {
            if (!TestUtils.ComparedArgumentsAreTheSameValue(invocation, ArgNames)) { return false; }

            var value = invocation.Arguments.First(a => ArgNames.Contains(a.Parameter?.Name)).Value;
            switch (invocation.TargetMethod.Name)
            {
                case "AreSame": return TestUtils.IsReferenceOrNull(value);
                case "AreNotSame": return TestUtils.IsBoxedValue(value);
                case "Contains":
                case "StartsWith":
                case "EndsWith":
                case "IsSubsetOf":
                    {
                        var constant = TestUtils.ConstantValueThroughConversions(value);
                        return !(constant.HasValue && constant.Value == null);
                    }
                default: return true;
            }
        }

        /// <summary><c>IsNull(null)</c>: the <c>value</c> is a constant null.</summary>
        private static bool ValueIsNullConstant(IInvocationOperation invocation)
        {
            var value = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Name == "value");
            if (value == null) { return false; }

            var constant = TestUtils.ConstantValueThroughConversions(value.Value);
            return constant.HasValue && constant.Value == null;
        }

    }
}
