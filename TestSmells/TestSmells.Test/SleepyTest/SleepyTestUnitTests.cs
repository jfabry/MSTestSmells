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

        // SleepyTest needs the Thread type. When the compilation has none (here: System.Threading.Thread.dll is left out of the
        // references), only SleepyTest stops, the other smells keep working: they used to be switched off with it, silently.
        // EmptyTest is the probe.
        [TestMethod]
        public Task OtherSmellsStillWorkWithoutThread() =>
            VerifyWithoutAssemblyAsync("EmptyTest", Corpus.Read("EmptyTest", "Emptytest.cs"), "System.Threading.Thread",
                Diag("EmptyTest", At(9, 21, 9, 32), "TestMethod1"));
    }
}
