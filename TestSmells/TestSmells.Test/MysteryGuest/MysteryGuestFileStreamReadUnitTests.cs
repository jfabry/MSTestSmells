using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    [TestClass]
    public class MysteryGuestFileStreamReadUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "FileStreamRead", file);

        [TestMethod]
        public Task BeginRead() =>
            VerifyAsync(Smell, Source("BeginRead.cs"),
                Diag(Smell, At(17, 24, 17, 64), "TestMethod"));

        [TestMethod]
        public Task EndRead() =>
            VerifyAsync(Smell, Source("EndRead.cs"),
                Diag(Smell, At(16, 24, 16, 47), "TestMethod"));

        [TestMethod]
        public Task Read() =>
            VerifyAsync(Smell, Source("Read.cs"),
                Diag(Smell, At(16, 24, 16, 44), "TestMethod"));

        [TestMethod]
        public Task ReadAsync() =>
            VerifyAsync(Smell, Source("ReadAsync.cs"),
                Diag(Smell, At(16, 30, 16, 55), "TestMethod"));

        [TestMethod]
        public Task ReadByte() =>
            VerifyAsync(Smell, Source("ReadByte.cs"),
                Diag(Smell, At(15, 24, 15, 39), "TestMethod"));
        // Bug: an instance call only counts when the instance's type is exactly FileStream, so reading through a subclass is missed.
        // Assumption: a subclass of FileStream reads from a file just as much as FileStream does.
        [TestMethod, TestCategory("KnownBug")]
        public Task ReadThroughSubclass() =>
            VerifyAsync(Smell, Source("ReadThroughSubclass.cs"),
                Diag(Smell, At(20, 24, 20, 44), "TestMethod"));
    }
}
