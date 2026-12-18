using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    [TestClass]
    public class MysteryGuestFileInfoReadUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "FileInfoRead", file);

        [TestMethod]
        public Task OpenText() =>
            VerifyAsync(Smell, Source("OpenText.cs"),
                Diag(Smell, At(13, 24, 13, 53), "TestMethod"));

        [TestMethod]
        public Task OpenRead() =>
            VerifyAsync(Smell, Source("OpenRead.cs"),
                Diag(Smell, At(13, 24, 13, 53), "TestMethod"));
    }
}
