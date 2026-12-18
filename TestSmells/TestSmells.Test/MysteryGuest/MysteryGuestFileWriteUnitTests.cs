using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A test that writes the file itself does not depend on an external one: it is not reported when it reads the file.
    [TestClass]
    public class MysteryGuestFileWriteUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "FileWrite", file);

        [TestMethod]
        public Task AppendAllLines() =>
            VerifyAsync(Smell, Source("AppendAllLines.cs"));

        [TestMethod]
        public Task AppendAllLinesAsync() =>
            VerifyAsync(Smell, Source("AppendAllLinesAsync.cs"));

        [TestMethod]
        public Task AppendAllText() =>
            VerifyAsync(Smell, Source("AppendAllText.cs"));

        [TestMethod]
        public Task AppendAllTextAsync() =>
            VerifyAsync(Smell, Source("AppendAllTextAsync.cs"));

        [TestMethod]
        public Task AppendText() =>
            VerifyAsync(Smell, Source("AppendText.cs"));

        [TestMethod]
        public Task Create() =>
            VerifyAsync(Smell, Source("Create.cs"));

        [TestMethod]
        public Task CreateText() =>
            VerifyAsync(Smell, Source("CreateText.cs"));

        [TestMethod]
        public Task OpenWrite() =>
            VerifyAsync(Smell, Source("OpenWrite.cs"));

        [TestMethod]
        public Task WriteAllBytes() =>
            VerifyAsync(Smell, Source("WriteAllBytes.cs"));

        [TestMethod]
        public Task WriteAllBytesAsync() =>
            VerifyAsync(Smell, Source("WriteAllBytesAsync.cs"));

        [TestMethod]
        public Task WriteAllLines() =>
            VerifyAsync(Smell, Source("WriteAllLines.cs"));

        [TestMethod]
        public Task WriteAllLinesAsync() =>
            VerifyAsync(Smell, Source("WriteAllLinesAsync.cs"));

        [TestMethod]
        public Task WriteAllText() =>
            VerifyAsync(Smell, Source("WriteAllText.cs"));

        [TestMethod]
        public Task WriteAllTextAsync() =>
            VerifyAsync(Smell, Source("WriteAllTextAsync.cs"));

        // FileMode.Create writes, whatever method opens the file.
        [TestMethod]
        public Task OpenWithCreateMode() =>
            VerifyAsync(Smell, Source("OpenWithCreateMode.cs"));

        // Copying creates the file that is read.
        [TestMethod]
        public Task Copy() =>
            VerifyAsync(Smell, Source("Copy.cs"));

        [TestMethod]
        public Task Move() =>
            VerifyAsync(Smell, Source("Move.cs"));

        // A limit: only the writes in the method itself are seen, not the ones in a helper that it calls.
        [TestMethod]
        public Task WriteInHelperIsNotSeen() =>
            VerifyAsync(Smell, Source("WriteInHelper.cs"),
                Diag(Smell, At(14, 24, 14, 46), "TestMethod"));
    }
}
