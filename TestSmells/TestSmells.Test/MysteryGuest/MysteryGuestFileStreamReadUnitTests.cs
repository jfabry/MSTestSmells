using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    [TestClass]
    // The diagnostic is where the file is opened (the `new FileStream`), once, not on each read call on the stream (MG-07).
    public class MysteryGuestFileStreamReadUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "FileStreamRead", file);

        [TestMethod]
        public Task BeginRead() =>
            VerifyAsync(Smell, Source("BeginRead.cs"),
                Diag(Smell, At(14, 24, 14, 59), "TestMethod"));

        [TestMethod]
        public Task EndRead() =>
            VerifyAsync(Smell, Source("EndRead.cs"),
                Diag(Smell, At(14, 24, 14, 59), "TestMethod"));

        [TestMethod]
        public Task Read() =>
            VerifyAsync(Smell, Source("Read.cs"),
                Diag(Smell, At(14, 24, 14, 59), "TestMethod"));

        [TestMethod]
        public Task ReadAsync() =>
            VerifyAsync(Smell, Source("ReadAsync.cs"),
                Diag(Smell, At(14, 24, 14, 59), "TestMethod"));

        [TestMethod]
        public Task ReadByte() =>
            VerifyAsync(Smell, Source("ReadByte.cs"),
                Diag(Smell, At(14, 24, 14, 59), "TestMethod"));

        // A subclass of FileStream reads from a file just as much as FileStream does, so a read through one is reported (an instance
        // call used to count only when the instance's type was exactly FileStream).
        [TestMethod]
        public Task ReadThroughSubclass() =>
            VerifyAsync(Smell, Source("ReadThroughSubclass.cs"),
                Diag(Smell, At(20, 24, 20, 44), "TestMethod"));
    }
}
