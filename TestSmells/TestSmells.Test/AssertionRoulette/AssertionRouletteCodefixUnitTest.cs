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

        private static string Source(params string[] path) => Corpus.Read(Smell, path);

        private static string FixSource(params string[] path) => Corpus.ReadFix(Smell, path);

        [TestMethod]
        public Task CodeFixTest() =>
            VerifyFixAsync<AssertionRouletteCodeFix>(Smell, FixSource("NoMessageFirst.cs"), FixSource("NoMessageFirstFixed.cs"),
                Diag(Smell, At(13, 13, 13, 39), "AreEqual"));

        // The overloads of Contains, StartsWith and EndsWith that take a StringComparison have the message before it: appending
        // it would give a call that does not compile.
        [TestMethod]
        public Task MessageGoesBeforeTheComparisonType() =>
            VerifyFixAsync<AssertionRouletteCodeFix>(Smell,
                Source("StringAssert", "ComparisonType", "NoMessageWithComparisonType.cs"),
                FixSource("StringAssert", "ComparisonType", "NoMessageWithComparisonTypeFixed.cs"),
                Diag(Smell, At(15, 13, 15, 66), "Contains"),
                Diag(Smell, At(16, 13, 16, 68), "StartsWith"),
                Diag(Smell, At(17, 13, 17, 66), "EndsWith"));

        // An empty message is already there: the fix fills it in instead of adding a second message argument.
        [TestMethod]
        public Task EmptyMessageIsReplaced() =>
            VerifyFixAsync<AssertionRouletteCodeFix>(Smell,
                Source("Assert", "EmptyMessage", "EmptyMessages.cs"),
                FixSource("Assert", "EmptyMessage", "EmptyMessagesFixed.cs"),
                Diag(Smell, At(15, 13, 15, 33), "IsTrue"),
                Diag(Smell, At(16, 13, 16, 35), "IsTrue"),
                Diag(Smell, At(17, 13, 17, 43), "IsTrue"),
                Diag(Smell, At(18, 13, 18, 35), "IsTrue"),
                Diag(Smell, At(19, 13, 19, 37), "IsTrue"),
                Diag(Smell, At(20, 13, 20, 36), "IsTrue"),
                Diag(Smell, At(21, 13, 21, 53), "IsTrue"));

        // With named arguments, a positional message after them would not compile when they are out of order: it is added by name.
        [TestMethod]
        public Task MessageIsNamedWhenTheArgumentsAre() =>
            VerifyFixAsync<AssertionRouletteCodeFix>(Smell,
                Source("Assert", "NamedArguments", "NoMessageNamed.cs"),
                FixSource("Assert", "NamedArguments", "NoMessageNamedFixed.cs"),
                Diag(Smell, At(15, 13, 15, 52), "AreEqual"),
                Diag(Smell, At(16, 13, 16, 100), "Contains"),
                Diag(Smell, At(17, 13, 17, 56), "IsTrue"));
    }
}
