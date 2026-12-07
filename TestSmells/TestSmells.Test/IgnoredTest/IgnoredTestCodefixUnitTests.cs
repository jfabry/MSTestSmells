using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using IgnoredTestCodeFix = TestSmells.IgnoredTest.IgnoredTestCodeFixProvider;

namespace TestSmells.Test.IgnoredTest
{
    [TestClass]
    public class IgnoredTestCodefixUnitTests
    {
        private const string Smell = "IgnoredTest";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task SimpleIgnoredTest() =>
            VerifyFixAsync<IgnoredTestCodeFix>(Smell, Source("SimpleIgnoredTest.cs"), FixSource("SimpleIgnoredTestFixed.cs"),
                Diag(Smell, At(11, 10, 11, 16), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListFirst() =>
            VerifyFixAsync<IgnoredTestCodeFix>(Smell, Source("IgnoredTestInListFirst.cs"), FixSource("IgnoredTestInListFirstFixed.cs"),
                Diag(Smell, At(10, 10, 10, 16), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListLast() =>
            VerifyFixAsync<IgnoredTestCodeFix>(Smell, Source("IgnoredTestInListLast.cs"), FixSource("IgnoredTestInListLastFixed.cs"),
                Diag(Smell, At(10, 22, 10, 28), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListMiddle() =>
            VerifyFixAsync<IgnoredTestCodeFix>(Smell, Source("IgnoredTestInListMiddle.cs"), FixSource("IgnoredTestInListMiddleFixed.cs"),
                Diag(Smell, At(10, 22, 10, 28), "TestMethod1"));
    }
}
