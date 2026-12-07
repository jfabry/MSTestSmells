using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using RedundantAssertionCodeFix = TestSmells.RedundantAssertion.RedundantAssertionCodeFixProvider;

namespace TestSmells.Test.RedundantAssertion
{
    [TestClass]
    public class RedundantAssertionCodefixUnitTests
    {
        private const string Smell = "RedundantAssertion";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task SameIdentifier() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, Source("SameIdentifier.cs"), FixSource("SameIdentifierFixed.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "AreEqual"));

        [TestMethod]
        public Task DeletesComments() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, Source("SameButWithComments.cs"), FixSource("SameButWithCommentsFixed.cs"),
                Diag(Smell, At(13, 13, 13, 44), "TestMethod1", "AreEqual"));
    }
}
