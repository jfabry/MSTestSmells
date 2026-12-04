using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using AssertionRouletteCodeFix = TestSmells.AssertionRoulette.AssertionRouletteCodeFixProvider;

namespace TestSmells.Test.AssertionRoulette
{
    [TestClass]
    public class AssertionRouletteCodefixUnitTests
    {
        private const string Smell = "AssertionRoulette";

        private static string Source(string file) => Corpus.Read(Smell, "Codefix", file);

        [TestMethod]
        public Task CodeFixTest() =>
            VerifyFixAsync<AssertionRouletteCodeFix>(Smell, Source("NoMessageFirst.cs"), Source("NoMessageFirstFixed.cs"),
                Diag(Smell, At(13, 13, 13, 39), "AreEqual"));
    }
}
