using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A test that writes the file itself does not depend on an external one: it is not reported when it reads the file. A test that
    // writes is still reported when it reads another file whose path is written out (CR-21).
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

        // Copying creates the file that is read, but the file that is copied is one from outside.
        [TestMethod]
        public Task Copy() =>
            VerifyAsync(Smell, Source("Copy.cs"),
                Diag(Smell, At(13, 13, 13, 50), "TestMethod"));

        [TestMethod]
        public Task Move() =>
            VerifyAsync(Smell, Source("Move.cs"),
                Diag(Smell, At(13, 13, 13, 50), "TestMethod"));

        // In a method that writes, a read is reported when its path is written out and the method does not write it, however the
        // path is put together; a computed path is not reported. The source of a copy or a move is read.
        [TestMethod]
        public Task FixedPaths() =>
            VerifyAsync(Smell, Source("FixedPaths.cs"),
                Diag(Smell, At(15, 24, 15, 60), "OtherFileThanTheOneWritten"),
                Diag(Smell, At(26, 30, 26, 80), "PathsPutTogether"),
                Diag(Smell, At(27, 30, 27, 70), "PathsPutTogether"),
                Diag(Smell, At(47, 13, 47, 48), "CopiesAndMoves"),
                Diag(Smell, At(48, 13, 48, 58), "CopiesAndMoves"),
                Diag(Smell, At(49, 13, 49, 51), "CopiesAndMoves"),
                Diag(Smell, At(69, 20, 69, 69), "InfosAndStreams"));

        // A limit: only the writes in the method itself are seen, not the ones in a helper that it calls.
        [TestMethod]
        public Task WriteInHelperIsNotSeen() =>
            VerifyAsync(Smell, Source("WriteInHelper.cs"),
                Diag(Smell, At(14, 24, 14, 46), "TestMethod"));
    }
}
