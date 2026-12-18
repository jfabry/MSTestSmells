using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A file that a test opens is reported once, where it is opened, whatever is done with the stream afterwards (MG-01, MG-07).
    [TestClass]
    public class MysteryGuestOpenUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "Open", file);

        // Opening a file by path is enough, without any read call.
        [TestMethod]
        public Task StreamReaderFromPath() =>
            VerifyAsync(Smell, Source("StreamReader.cs"),
                Diag(Smell, At(13, 24, 13, 46), "TestMethod"));

        [TestMethod]
        public Task FileStreamAlone() =>
            VerifyAsync(Smell, Source("FileStreamAlone.cs"),
                Diag(Smell, At(13, 24, 13, 59), "TestMethod"));

        // The stream is typed Stream: the read on it is not recognized, the opening is.
        [TestMethod]
        public Task StreamVariable() =>
            VerifyAsync(Smell, Source("StreamVariable.cs"),
                Diag(Smell, At(13, 29, 13, 64), "TestMethod"));

        // One file, one diagnostic: the read on the variable that holds the stream is not reported on top of the opening.
        [TestMethod]
        public Task OpenReadThenRead() =>
            VerifyAsync(Smell, Source("OpenReadThenRead.cs"),
                Diag(Smell, At(13, 26, 13, 45), "TestMethod"));

        [TestMethod]
        public Task UsingStreamReader() =>
            VerifyAsync(Smell, Source("UsingStreamReader.cs"),
                Diag(Smell, At(13, 33, 13, 55), "TestMethod"));

        // The read is made on the opening itself.
        [TestMethod]
        public Task ChainedRead() =>
            VerifyAsync(Smell, Source("ChainedRead.cs"),
                Diag(Smell, At(14, 24, 14, 43), "TestMethod"));

        // A stream that the test did not open (here a field) is still reported at the read call.
        [TestMethod]
        public Task ReadOnStreamFromField() =>
            VerifyAsync(Smell, Source("ReadOnStreamFromField.cs"),
                Diag(Smell, At(15, 24, 15, 50), "TestMethod"));
    }
}
