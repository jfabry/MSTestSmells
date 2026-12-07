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
    }
}
