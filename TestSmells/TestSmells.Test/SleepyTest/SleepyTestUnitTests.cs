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
                Diag(Smell, At(16, 13, 16, 31), "TestMethod1", "Thread.Sleep"));

        [TestMethod]
        public Task TimespanSleepyTest() =>
            VerifyAsync(Smell, Source("TimespanSleepyTest.cs"),
                Diag(Smell, At(20, 13, 20, 35), "TestMethod1", "Thread.Sleep"));

        [TestMethod]
        public Task TestWithoutSleep() =>
            VerifyAsync(Smell, Source("TestWithoutSleep.cs"));

        // Task.Delay is reported as well, awaited or not, with a token, in a lambda. The overloads of Task.Delay that take a
        // TimeProvider are not: with a fake clock they do not wait for real.
        [TestMethod]
        public Task TaskDelay() =>
            VerifyAsync(Smell, Source("TaskDelay.cs"),
                Diag(Smell, At(14, 19, 14, 32), "Awaited", "Task.Delay"),
                Diag(Smell, At(20, 13, 20, 53), "Waited", "Task.Delay"),
                Diag(Smell, At(26, 19, 26, 56), "WithACancellationToken", "Task.Delay"),
                Diag(Smell, At(32, 46, 32, 59), "InALambda", "Task.Delay"));

        [TestMethod]
        public Task TaskDelayWithATimeProviderIsNotReported() =>
            VerifyAsync(Smell, Source("TaskDelayWithATimeProvider.cs"));

        // Where the call is does not matter: in a lambda, in a local function, qualified, or through a using static
        [TestMethod]
        public Task ShapesOfTheCall() =>
            VerifyAsync(Smell, Source("Shapes.cs"),
                Diag(Smell, At(15, 34, 15, 66), "InALambdaAndALocalFunction", "Thread.Sleep"),
                Diag(Smell, At(16, 28, 16, 60), "InALambdaAndALocalFunction", "Thread.Sleep"),
                Diag(Smell, At(24, 13, 24, 21), "UsingStaticSleep", "Thread.Sleep"),
                Diag(Smell, At(30, 19, 30, 27), "UsingStaticDelay", "Task.Delay"));

        // What waits for a condition or an event is the cure for a sleep, not the smell
        [TestMethod]
        public Task OtherWaitsAreNotReported() =>
            VerifyAsync(Smell, Source("OtherWaits.cs"));

        // A sleep in [TestInitialize], [TestCleanup] or [ClassCleanup] is not reported (they are not tests; the maintainer's choice, SL-02):
        // only the sleep of the test method is
        [TestMethod]
        public Task SetupAndCleanupAreNotAnalyzed() =>
            VerifyAsync(Smell, Source("SetupAndCleanup.cs"),
                Diag(Smell, At(31, 13, 31, 28), "Test", "Thread.Sleep"));

        // A sleep in a helper of the test class, or of a base class of it, is reported where the test calls or passes on the helper, also
        // through other helpers (CR-29). A method of another class is not a helper.
        [TestMethod]
        public Task ASleepInAHelperIsReportedInTheTest() =>
            VerifyAsync(Smell, Source("Helpers.cs"),
                Diag(Smell, At(46, 13, 46, 20), "CallsAHelper", "Thread.Sleep through 'Pause'"),
                Diag(Smell, At(52, 19, 52, 26), "CallsAnAsyncHelper", "Task.Delay through 'Later'"),
                Diag(Smell, At(58, 13, 58, 30), "CallsThroughAnotherHelper", "Thread.Sleep through 'PauseIndirectly'"),
                Diag(Smell, At(64, 13, 64, 29), "CallsAHelperOfTheBaseClass", "Thread.Sleep through 'PauseInTheBase'"),
                Diag(Smell, At(70, 31, 70, 36), "PassesAHelperOn", "Thread.Sleep through 'Pause'"),
                Diag(Smell, At(86, 28, 86, 43), "CallsALocalFunction", "Thread.Sleep"));

        // Known limit: the code of a base class in another project cannot be read, so its helpers are not followed
        [TestMethod]
        public Task AHelperOfABaseClassInAnotherProjectIsNotFollowed() =>
            VerifyWithLibraryAsync(Smell, Source("ClassWithABaseInALibrary.cs"), Source("BaseInALibrary.cs"));

        // SleepyTest looks up Thread.Sleep and Task.Delay on their own. When the compilation has no Thread (here: System.Threading.Thread.dll
        // is left out of the references), Task.Delay is still reported, and the other smells keep working: they used to be switched off
        // with it, silently. EmptyTest is the probe.
        [TestMethod]
        public Task TaskDelayStillWorksWithoutThread() =>
            VerifyWithoutAssemblyAsync(Smell, Source("TaskDelay.cs"), "System.Threading.Thread",
                Diag(Smell, At(14, 19, 14, 32), "Awaited", "Task.Delay"),
                Diag(Smell, At(20, 13, 20, 53), "Waited", "Task.Delay"),
                Diag(Smell, At(26, 19, 26, 56), "WithACancellationToken", "Task.Delay"),
                Diag(Smell, At(32, 46, 32, 59), "InALambda", "Task.Delay"));

        // SleepyTest needs the Thread type for Thread.Sleep. When the compilation has none (here: System.Threading.Thread.dll is left out of the
        // references), only SleepyTest stops, the other smells keep working: they used to be switched off with it, silently.
        // EmptyTest is the probe.
        [TestMethod]
        public Task OtherSmellsStillWorkWithoutThread() =>
            VerifyWithoutAssemblyAsync("EmptyTest", Corpus.Read("EmptyTest", "Emptytest.cs"), "System.Threading.Thread",
                Diag("EmptyTest", At(9, 21, 9, 32), "TestMethod1"));
    }
}
