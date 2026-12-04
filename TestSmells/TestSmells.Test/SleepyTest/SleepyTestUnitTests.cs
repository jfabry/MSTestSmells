using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.SleepyTest
{
    [TestClass]
    public class SleepyTestUnitTests
    {
        private const string Smell = "SleepyTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SimpleSleepyTest() =>
            VerifyAsync(Smell, Source("SimpleSleepyTest.cs"),
                Diag(Smell, At(16, 13, 16, 31), "TestMethod1"));

        [TestMethod]
        public Task TimespanSleepyTest() =>
            VerifyAsync(Smell, Source("TimespanSleepyTest.cs"),
                Diag(Smell, At(20, 13, 20, 35), "TestMethod1"));

        [TestMethod]
        public Task TestWithoutSleep() =>
            VerifyAsync(Smell, Source("TestWithoutSleep.cs"));
    }
}
