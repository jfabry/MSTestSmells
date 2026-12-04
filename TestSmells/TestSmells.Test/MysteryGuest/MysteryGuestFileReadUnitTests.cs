using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    [TestClass]
    public class MysteryGuestFileReadUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "FileRead", file);

        [TestMethod]
        public Task ReadAllBytes() =>
            VerifyAsync(Smell, Source("ReadAllBytes.cs"),
                Diag(Smell, At(13, 24, 13, 47), "TestMethod"));

        [TestMethod]
        public Task ReadAllBytesAsync() =>
            VerifyAsync(Smell, Source("ReadAllBytesAsync.cs"),
                Diag(Smell, At(13, 30, 13, 58), "TestMethod"));

        [TestMethod]
        public Task ReadAllLines() =>
            VerifyAsync(Smell, Source("ReadAllLines.cs"),
                Diag(Smell, At(13, 24, 13, 47), "TestMethod"));

        [TestMethod]
        public Task ReadAllLinesAsync() =>
            VerifyAsync(Smell, Source("ReadAllLinesAsync.cs"),
                Diag(Smell, At(13, 30, 13, 58), "TestMethod"));

        [TestMethod]
        public Task ReadAllText() =>
            VerifyAsync(Smell, Source("ReadAllText.cs"),
                Diag(Smell, At(13, 24, 13, 46), "TestMethod"));

        [TestMethod]
        public Task ReadAllTextAsync() =>
            VerifyAsync(Smell, Source("ReadAllTextAsync.cs"),
                Diag(Smell, At(13, 30, 13, 57), "TestMethod"));

        [TestMethod]
        public Task ReadLines() =>
            VerifyAsync(Smell, Source("ReadLines.cs"),
                Diag(Smell, At(13, 24, 13, 44), "TestMethod"));

        [TestMethod]
        public Task ReadLinesAsync() =>
            VerifyAsync(Smell, Source("ReadLinesAsync.cs"),
                Diag(Smell, At(13, 41, 13, 66), "TestMethod"));

        [TestMethod]
        public Task OpenRead() =>
            VerifyAsync(Smell, Source("OpenRead.cs"),
                Diag(Smell, At(13, 24, 13, 43), "TestMethod"));
    }
}
