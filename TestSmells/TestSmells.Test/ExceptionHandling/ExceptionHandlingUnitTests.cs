using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.ExceptionHandling
{
    [TestClass]
    public class ExceptionHandlingUnitTests
    {
        private const string Smell = "ExceptionHandling";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task TryCatch() =>
            VerifyAsync(Smell, Source("TryCatch.cs"),
                Diag(Smell, At(16, 13, 23, 14), "TestMethod1", "handles exceptions"));

        [TestMethod]
        public Task Throw() =>
            VerifyAsync(Smell, Source("Throw.cs"),
                Diag(Smell, At(19, 13, 19, 53), "TestMethod1", "throws an exception"));

        [TestMethod]
        public Task TryCatchFinally() =>
            VerifyAsync(Smell, Source("TryCatchFinally.cs"),
                Diag(Smell, At(16, 13, 23, 14), "TestMethod1", "handles exceptions"));

        [TestMethod]
        public Task Cleantest() =>
            VerifyAsync(Smell, Source("Cleantest.cs"));
    }
}
