using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using ObviousFailCodeFix = TestSmells.ObviousFail.ObviousFailCodeFixProvider;

namespace TestSmells.Test.ObviousFail
{
    [TestClass]
    public class ObviousFailUnitTests
    {
        private const string Smell = "ObviousFail";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task IsTrueFalse() =>
            VerifyAsync(Smell, Source("isTrueFalse.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsTrue(false)"));

        [TestMethod]
        public Task IsFalseTrue() =>
            VerifyAsync(Smell, Source("isFalseTrue.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsFalse(true)"));

        [TestMethod]
        public Task IsFalseTrueFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, Source("isFalseTrue.cs"), FixSource("isFalseTrueFixed.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsFalse(true)"));

        [TestMethod]
        public Task IsTrueFalseFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, Source("isTrueFalse.cs"), FixSource("isTrueFalseFixed.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsTrue(false)"));

        [TestMethod]
        public Task IsFalseTrueCommentFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("isFalseTrueComment.cs"), FixSource("isFalseTrueCommentFixed.cs"),
                Diag(Smell, At(14, 13, 14, 48), "Assert.IsFalse(true, \"Should Fail\")"));
        // Bug: the analyzer casts argumentList[0].Syntax to ArgumentSyntax, which throws InvalidCastException when the argument is
        // parenthesized (its syntax is then the inner expression). The exception shows up as AD0001, which the framework reports.
        // Expected: no crash, and nothing to report for a condition that is not a literal.
        [TestMethod, TestCategory("KnownBug")]
        public Task ParenthesizedConditionDoesNotCrash() =>
            VerifyAsync(Smell, Source("ParenthesizedCondition.cs"));

        // Assumption: a parenthesized literal is as obvious a failure as a bare one, so it is reported like Assert.IsTrue(false).
        [TestMethod, TestCategory("KnownBug")]
        public Task ParenthesizedFalseLiteralIsReported() =>
            VerifyAsync(Smell, Source("ParenthesizedFalse.cs"),
                Diag(Smell, At(11, 13, 11, 35), "Assert.IsTrue((false))"));

        // Bug: the analyzer looks at the first argument as written, not at the 'condition' parameter, so a named argument that
        // comes second is missed.
        [TestMethod, TestCategory("KnownBug")]
        public Task NamedConditionAfterMessageIsReported() =>
            VerifyAsync(Smell, Source("NamedConditionAfterMessage.cs"),
                Diag(Smell, At(11, 13, 11, 58), "Assert.IsFalse(message: \"x\", condition: true)"));
    }
}
