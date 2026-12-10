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

        // A parenthesized condition that is not a literal does not crash the analyzer (a cast to ArgumentSyntax used to throw, which
        // shows up as AD0001) and is not reported.
        [TestMethod]
        public Task ParenthesizedConditionDoesNotCrash() =>
            VerifyAsync(Smell, Source("ParenthesizedCondition.cs"));

        // A parenthesized literal is as obvious a failure as a bare one, so it is reported like Assert.IsTrue(false).
        [TestMethod]
        public Task ParenthesizedFalseLiteralIsReported() =>
            VerifyAsync(Smell, Source("ParenthesizedFalse.cs"),
                Diag(Smell, At(11, 13, 11, 35), "Assert.IsTrue((false))"));

        // The condition is found by its parameter, not by its position: a named argument that is written second is reported too.
        [TestMethod]
        public Task NamedConditionAfterMessageIsReported() =>
            VerifyAsync(Smell, Source("NamedConditionAfterMessage.cs"),
                Diag(Smell, At(11, 13, 11, 58), "Assert.IsFalse(message: \"x\", condition: true)"));

        // A constant expression is as obvious a failure as a literal: a comparison of literals, a negation and a const field are
        // reported. A constant with the value that passes (IsTrue(true), IsFalse(false)) and a condition that is not a constant
        // are not.
        [TestMethod]
        public Task ConstantExpressionsAreReported() =>
            VerifyAsync(Smell, Source("ConstantExpression.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsTrue(1 > 2)"),
                Diag(Smell, At(15, 13, 15, 35), "Assert.IsFalse(!false)"),
                Diag(Smell, At(16, 13, 16, 36), "Assert.IsTrue(Disabled)"));
    }
}
