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

        private static readonly string[] SmellSpecificAssertionMethodNames = { "IsTrue", "IsFalse", "AreNotEqual", "AreNotSame", "AreSame", "AreNotEquivalent", "IsNotSubsetOf" };

        // The parameters that hold the two values the assertions compare: AreNotEqual and AreNotSame (notExpected, actual), AreSame and
        // AreNotEquivalent (expected, actual), IsNotSubsetOf (subset, superset).
        private static readonly string[] ComparedParameters = { "expected", "actual", "notExpected", "subset", "superset" };

        /// <summary>
        /// The IsTrue and IsFalse overloads, and the AreNotEqual, AreNotSame, AreSame, AreNotEquivalent and IsNotSubsetOf ones.
        /// </summary>
        internal static HashSet<IMethodSymbol> RelevantAssertions(Compilation compilation)
        {
            return TestUtils.GetAssertionMethodSymbols(compilation, SmellSpecificAssertionMethodNames);
        }

        /// <summary>
        /// Returns an action that reports some of the assertions that can only fail, so that <c>Assert.Fail()</c> says what it does:
        /// the ones below, and not for example <c>AreEqual(1, 2)</c> or <c>IsNull("x")</c>.
        /// (1) <c>Assert.IsTrue(false)</c> and <c>Assert.IsFalse(true)</c>: an assertion whose <c>condition</c> argument is a constant
        /// expression with the value that makes it fail: a literal, but also <c>!true</c>, <c>1 &gt; 2</c> or a <c>const</c> field,
        /// as the compiler evaluates it. For the <c>bool?</c> overloads a null condition fails too (<c>IsTrue(null)</c> and
        /// <c>IsFalse(null)</c>), and so does a constant under a conversion (<c>(bool?)false</c>, which the compiler does not make a
        /// constant itself). The argument is found by its parameter, so it does not matter where it is written
        /// (<c>message: "x", condition: true</c>).
        /// (2) <c>AreNotEqual</c>, <c>AreNotSame</c>, <c>AreNotEquivalent</c> and <c>IsNotSubsetOf</c> (<c>Assert</c> and
        /// <c>CollectionAssert</c>) whose two compared arguments are the same value (<c>Assert.AreNotEqual(x, x)</c>, see
        /// <see cref="TestUtils.ComparedArgumentsAreTheSameValue"/>): a value is equal to, the same as, equivalent to and a subset of
        /// itself. <c>AreNotSame</c> is only reported for a reference (<see cref="TestUtils.IsReferenceOrNull"/>): each argument of a value
        /// type is boxed into a new object, so <c>AreNotSame(i, i)</c> passes (RedundantAssertion's), and a <c>Nullable</c> can be either.
        /// (3) <c>AreSame</c> of a value of a value type, <c>Assert.AreSame(i, i)</c>: the same two boxes, which are never the same
        /// object (<see cref="TestUtils.IsBoxedValue"/>).
        /// The message shows the invocation text on one line (<see cref="TestUtils.OneLine"/>).
        /// </summary>
        internal static Action<OperationAnalysisContext> AnalyzeAssertions(HashSet<IMethodSymbol> assertionMethods)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                var targetMethod = invocation.TargetMethod;

                if (!TestUtils.MethodIsInList(targetMethod, assertionMethods)) { return; }

                var fails = targetMethod.Name == "IsTrue" || targetMethod.Name == "IsFalse"
                    ? ConditionAlwaysFails(invocation)
                    : ComparedValueIsTheSame(invocation);
                if (fails)
                {
                    var diagnosticExpected = Diagnostic.Create(Rule, invocation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), TestUtils.OneLine(invocation.Syntax));
                    context.ReportDiagnostic(diagnosticExpected);
                }
            };
        }

        /// <summary>
        /// <c>IsTrue(false)</c>, <c>IsFalse(true)</c>: the <c>condition</c> is a constant (looking through the conversions of a
        /// <c>bool?</c>) that is not what the assertion asks for; for a <c>bool?</c>, null fails both.
        /// </summary>
        private static bool ConditionAlwaysFails(IInvocationOperation invocation)
        {
            var condition = invocation.Arguments.FirstOrDefault(a => a.Parameter?.Name == "condition");
            if (condition == null) { return false; }

            //the value the compiler computes for the condition, if it is a constant: a bool, or null for a bool? (null is neither true
            //nor false). (bool?)false is no constant for the compiler, so the conversions are looked through to the constant (not
            //the ones that call a user-defined operator: what that does with the constant is not known).
            var constant = TestUtils.ConstantValueThroughConversions(condition.Value);
            if (!constant.HasValue) { return false; }

            var expectsTrue = invocation.TargetMethod.Name == "IsTrue";
            return constant.Value is bool conditionValue ? conditionValue != expectsTrue : constant.Value == null;
        }

        /// <summary>
        /// <c>AreNotEqual(x, x)</c> and the like: the two compared arguments are the same value, and the assertion wants two different
        /// ones. <c>AreNotSame</c> wants it to be a reference (a value of a value type is boxed twice, so it passes) and <c>AreSame</c>
        /// wants it to be a value type (for which it fails).
        /// </summary>
        private static bool ComparedValueIsTheSame(IInvocationOperation invocation)
        {
            if (!TestUtils.ComparedArgumentsAreTheSameValue(invocation, ComparedParameters)) { return false; }

            var value = invocation.Arguments.First(a => ComparedParameters.Contains(a.Parameter?.Name)).Value;
            switch (invocation.TargetMethod.Name)
            {
                case "AreNotSame": return TestUtils.IsReferenceOrNull(value);
                case "AreSame": return TestUtils.IsBoxedValue(value);
                default: return true;
            }
        }
    }
}
