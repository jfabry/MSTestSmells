using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.AssertionRoulette
{
    [TestClass]
    public class AssertionRouletteCollectionAssertUnitTests
    {
        private const string Smell = "AssertionRoulette";

        private static string Source(string folder, string file) => Corpus.Read(Smell, "CollectionAssert", folder, file);

        [TestMethod]
        public Task AllItemsAreInstancesOfTypeWithMessage() =>
            VerifyAsync(Smell, Source("AllItemsAreInstancesOfType", "MessageBoth.cs"));

        [TestMethod]
        public Task AllItemsAreInstancesOfTypeWithoutMessage() =>
            VerifyAsync(Smell, Source("AllItemsAreInstancesOfType", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 72), "AllItemsAreInstancesOfType"),
                Diag(Smell, At(17, 13, 17, 72), "AllItemsAreInstancesOfType"));

        [TestMethod]
        public Task AllItemsAreNotNullWithMessage() =>
            VerifyAsync(Smell, Source("AllItemsAreNotNull", "MessageBoth.cs"));

        [TestMethod]
        public Task AllItemsAreNotNullWithoutMessage() =>
            VerifyAsync(Smell, Source("AllItemsAreNotNull", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 51), "AllItemsAreNotNull"),
                Diag(Smell, At(17, 13, 17, 51), "AllItemsAreNotNull"));

        [TestMethod]
        public Task AllItemsAreUniqueWithMessage() =>
            VerifyAsync(Smell, Source("AllItemsAreUnique", "MessageBoth.cs"));

        [TestMethod]
        public Task AllItemsAreUniqueWithoutMessage() =>
            VerifyAsync(Smell, Source("AllItemsAreUnique", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 50), "AllItemsAreUnique"),
                Diag(Smell, At(17, 13, 17, 50), "AllItemsAreUnique"));

        [TestMethod]
        public Task AreEqualWithMessage() =>
            VerifyAsync(Smell, Source("AreEqual", "MessageBoth.cs"));

        [TestMethod]
        public Task AreEqualWithoutMessage() =>
            VerifyAsync(Smell, Source("AreEqual", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 44), "AreEqual"),
                Diag(Smell, At(17, 13, 17, 44), "AreEqual"));

        [TestMethod]
        public Task AreEquivalentWithMessage() =>
            VerifyAsync(Smell, Source("AreEquivalent", "MessageBoth.cs"));

        [TestMethod]
        public Task AreEquivalentWithoutMessage() =>
            VerifyAsync(Smell, Source("AreEquivalent", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 49), "AreEquivalent"),
                Diag(Smell, At(17, 13, 17, 49), "AreEquivalent"));

        [TestMethod]
        public Task AreNotEqualWithMessage() =>
            VerifyAsync(Smell, Source("AreNotEqual", "MessageBoth.cs"));

        [TestMethod]
        public Task AreNotEqualWithoutMessage() =>
            VerifyAsync(Smell, Source("AreNotEqual", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 47), "AreNotEqual"),
                Diag(Smell, At(17, 13, 17, 47), "AreNotEqual"));

        [TestMethod]
        public Task AreNotEquivalentWithMessage() =>
            VerifyAsync(Smell, Source("AreNotEquivalent", "MessageBoth.cs"));

        [TestMethod]
        public Task AreNotEquivalentWithoutMessage() =>
            VerifyAsync(Smell, Source("AreNotEquivalent", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 52), "AreNotEquivalent"),
                Diag(Smell, At(17, 13, 17, 52), "AreNotEquivalent"));

        [TestMethod]
        public Task ContainsWithMessage() =>
            VerifyAsync(Smell, Source("Contains", "MessageBoth.cs"));

        [TestMethod]
        public Task ContainsWithoutMessage() =>
            VerifyAsync(Smell, Source("Contains", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 44), "Contains"),
                Diag(Smell, At(17, 13, 17, 44), "Contains"));

        [TestMethod]
        public Task DoesNotContainWithMessage() =>
            VerifyAsync(Smell, Source("DoesNotContain", "MessageBoth.cs"));

        [TestMethod]
        public Task DoesNotContainWithoutMessage() =>
            VerifyAsync(Smell, Source("DoesNotContain", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 50), "DoesNotContain"),
                Diag(Smell, At(17, 13, 17, 50), "DoesNotContain"));

        [TestMethod]
        public Task IsNotSubsetOfWithMessage() =>
            VerifyAsync(Smell, Source("IsNotSubsetOf", "MessageBoth.cs"));

        [TestMethod]
        public Task IsNotSubsetOfWithoutMessage() =>
            VerifyAsync(Smell, Source("IsNotSubsetOf", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 49), "IsNotSubsetOf"),
                Diag(Smell, At(17, 13, 17, 49), "IsNotSubsetOf"));

        [TestMethod]
        public Task IsSubsetOfWithMessage() =>
            VerifyAsync(Smell, Source("IsSubsetOf", "MessageBoth.cs"));

        [TestMethod]
        public Task IsSubsetOfWithoutMessage() =>
            VerifyAsync(Smell, Source("IsSubsetOf", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 46), "IsSubsetOf"),
                Diag(Smell, At(17, 13, 17, 46), "IsSubsetOf"));
    }
}
