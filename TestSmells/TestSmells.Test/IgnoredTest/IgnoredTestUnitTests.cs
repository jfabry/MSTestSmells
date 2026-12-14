using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.IgnoredTest
{
    [TestClass]
    public class IgnoredTestUnitTests
    {
        private const string Smell = "IgnoredTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SimpleIgnoredTest() =>
            VerifyAsync(Smell, Source("SimpleIgnoredTest.cs"),
                Diag(Smell, At(11, 10, 11, 16), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListFirst() =>
            VerifyAsync(Smell, Source("IgnoredTestInListFirst.cs"),
                Diag(Smell, At(10, 10, 10, 16), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListLast() =>
            VerifyAsync(Smell, Source("IgnoredTestInListLast.cs"),
                Diag(Smell, At(10, 22, 10, 28), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListMiddle() =>
            VerifyAsync(Smell, Source("IgnoredTestInListMiddle.cs"),
                Diag(Smell, At(10, 22, 10, 28), "TestMethod1"));

        [TestMethod]
        public Task NotIgnoredTest() =>
            VerifyAsync(Smell, Source("NotIgnoredTest.cs"));

        // The [Ignore] is on a test method of an abstract base class without [TestClass]. MSTest runs (here: skips) it in the derived
        // [TestClass], so it is reported like any other (see EmptyTestUnitTests for the rules about base classes).
        [TestMethod]
        public Task IgnoredTestInAbstractBaseClass() =>
            VerifyAsync(Smell, Source("AbstractBase.cs"),
                Diag(Smell, At(8, 10, 8, 16), "TestMethod1"));
    }
}
