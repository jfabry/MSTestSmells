using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.AssertionRoulette
{
    [TestClass]
    public class AssertionRouletteStringAssertUnitTests
    {
        private const string Smell = "AssertionRoulette";

        private static string Source(string folder, string file) => Corpus.Read(Smell, "StringAssert", folder, file);

        [TestMethod]
        public Task ContainsWithMessage() =>
            VerifyAsync(Smell, Source("Contains", "MessageBoth.cs"));

        [TestMethod]
        public Task ContainsWithoutMessage() =>
            VerifyAsync(Smell, Source("Contains", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 40), "Contains"),
                Diag(Smell, At(17, 13, 17, 40), "Contains"));

        [TestMethod]
        public Task DoesNotMatchWithMessage() =>
            VerifyAsync(Smell, Source("DoesNotMatch", "MessageBoth.cs"));

        [TestMethod]
        public Task DoesNotMatchWithoutMessage() =>
            VerifyAsync(Smell, Source("DoesNotMatch", "NoMessageBoth.cs"),
                Diag(Smell, At(15, 13, 15, 45), "DoesNotMatch"),
                Diag(Smell, At(18, 13, 18, 45), "DoesNotMatch"));

        [TestMethod]
        public Task EndsWithWithMessage() =>
            VerifyAsync(Smell, Source("EndsWith", "MessageBoth.cs"));

        [TestMethod]
        public Task EndsWithWithoutMessage() =>
            VerifyAsync(Smell, Source("EndsWith", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 40), "EndsWith"),
                Diag(Smell, At(17, 13, 17, 40), "EndsWith"));

        [TestMethod]
        public Task MatchesWithMessage() =>
            VerifyAsync(Smell, Source("Matches", "MessageBoth.cs"));

        [TestMethod]
        public Task MatchesWithoutMessage() =>
            VerifyAsync(Smell, Source("Matches", "NoMessageBoth.cs"),
                Diag(Smell, At(15, 13, 15, 40), "Matches"),
                Diag(Smell, At(18, 13, 18, 40), "Matches"));

        [TestMethod]
        public Task StartsWithWithMessage() =>
            VerifyAsync(Smell, Source("StartsWith", "MessageBoth.cs"));

        [TestMethod]
        public Task StartsWithWithoutMessage() =>
            VerifyAsync(Smell, Source("StartsWith", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 42), "StartsWith"),
                Diag(Smell, At(17, 13, 17, 42), "StartsWith"));

        // Contains, StartsWith and EndsWith also have overloads with a StringComparison, and there the message comes before it:
        // (value, substring, message, comparisonType[, parameters]). The message is not the last parameter, nor followed only by "parameters".
        [TestMethod]
        public Task MessageBeforeComparisonTypeIsAMessage() =>
            VerifyAsync(Smell, Source("ComparisonType", "MessageBeforeComparisonType.cs"));

        [TestMethod]
        public Task ComparisonTypeWithoutMessage() =>
            VerifyAsync(Smell, Source("ComparisonType", "NoMessageWithComparisonType.cs"),
                Diag(Smell, At(15, 13, 15, 66), "Contains"),
                Diag(Smell, At(16, 13, 16, 68), "StartsWith"),
                Diag(Smell, At(17, 13, 17, 66), "EndsWith"));
    }
}
