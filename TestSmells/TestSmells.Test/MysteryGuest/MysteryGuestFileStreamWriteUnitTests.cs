using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A write on a FileStream exempts the test, although the stream is opened in a mode that reads.
    [TestClass]
    public class MysteryGuestFileStreamWriteUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "FileStreamWrite", file);

        [TestMethod]
        public Task BeginWrite() =>
            VerifyAsync(Smell, Source("BeginWrite.cs"));

        [TestMethod]
        public Task EndWrite() =>
            VerifyAsync(Smell, Source("EndWrite.cs"));

        [TestMethod]
        public Task Write() =>
            VerifyAsync(Smell, Source("Write.cs"));

        [TestMethod]
        public Task WriteAsync() =>
            VerifyAsync(Smell, Source("WriteAsync.cs"));

        [TestMethod]
        public Task WriteByte() =>
            VerifyAsync(Smell, Source("WriteByte.cs"));
    }
}
