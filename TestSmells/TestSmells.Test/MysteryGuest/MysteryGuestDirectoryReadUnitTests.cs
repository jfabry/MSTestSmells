using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A folder is an external resource like a file: listing it, or checking that it exists, counts (MG-01).
    [TestClass]
    public class MysteryGuestDirectoryReadUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "DirectoryRead", file);

        [TestMethod]
        public Task GetFiles() =>
            VerifyAsync(Smell, Source("GetFiles.cs"),
                Diag(Smell, At(13, 24, 13, 48), "TestMethod"));

        [TestMethod]
        public Task Exists() =>
            VerifyAsync(Smell, Source("Exists.cs"),
                Diag(Smell, At(13, 24, 13, 46), "TestMethod"));

        [TestMethod]
        public Task EnumerateDirectories() =>
            VerifyAsync(Smell, Source("EnumerateDirectories.cs"),
                Diag(Smell, At(13, 24, 13, 60), "TestMethod"));

        [TestMethod]
        public Task DirectoryInfoGetFiles() =>
            VerifyAsync(Smell, Source("DirectoryInfoGetFiles.cs"),
                Diag(Smell, At(13, 24, 13, 58), "TestMethod"));
    }
}
