using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // Writers, creating a folder and a stream that is opened to be written are writes too (MG-06).
    [TestClass]
    public class MysteryGuestOtherWriteUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "StreamWrite", file);

        [TestMethod]
        public Task StreamWriter() =>
            VerifyAsync(Smell, Source("StreamWriter.cs"));

        [TestMethod]
        public Task FileStreamCreate() =>
            VerifyAsync(Smell, Source("FileStreamCreate.cs"));

        [TestMethod]
        public Task FileInfoCreate() =>
            VerifyAsync(Smell, Source("FileInfoCreate.cs"));

        [TestMethod]
        public Task CreateDirectory() =>
            VerifyAsync(Smell, Corpus.Read(Smell, "DirectoryWrite", "CreateDirectory.cs"));
    }
}
