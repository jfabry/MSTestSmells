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

        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task CodeFixTest() =>
            VerifyFixAsync<AssertionRouletteCodeFix>(Smell, FixSource("NoMessageFirst.cs"), FixSource("NoMessageFirstFixed.cs"),
                Diag(Smell, At(13, 13, 13, 39), "AreEqual"));
    }
}
