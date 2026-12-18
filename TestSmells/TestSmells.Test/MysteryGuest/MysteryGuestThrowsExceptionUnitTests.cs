using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A read in the action of ThrowsException<FileNotFoundException> (or DirectoryNotFoundException) expects the file not to be there:
    // it does not depend on the contents of an external file (MG-08).
    [TestClass]
    public class MysteryGuestThrowsExceptionUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "ThrowsException", file);

        [TestMethod]
        public Task FileNotFound() =>
            VerifyAsync(Smell, Source("FileNotFound.cs"));

        [TestMethod]
        public Task DirectoryNotFound() =>
            VerifyAsync(Smell, Source("DirectoryNotFound.cs"));

        [TestMethod]
        public Task ThrowsExceptionAsync() =>
            VerifyAsync(Smell, Source("Async.cs"));

        // Any other exception says nothing about the file being missing.
        [TestMethod]
        public Task OtherExceptionIsReported() =>
            VerifyAsync(Smell, Source("OtherException.cs"),
                Diag(Smell, At(13, 55, 13, 77), "TestMethod"));

        [TestMethod]
        public Task ReadOutsideTheActionIsReported() =>
            VerifyAsync(Smell, Source("ReadOutsideTheAction.cs"),
                Diag(Smell, At(14, 24, 14, 61), "TestMethod"));
    }
}
