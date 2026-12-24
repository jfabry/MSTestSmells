using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;
using System.Threading.Tasks;

namespace Corpus
{
    public class SleepyTest_Helpers_Base
    {
        protected void PauseInTheBase()
        {
            Thread.Sleep(1);
        }
    }

    public static class SleepyTest_Helpers_Other
    {
        public static void Pause()
        {
            Thread.Sleep(1);
        }
    }

    [TestClass]
    public class SleepyTest_Helpers : SleepyTest_Helpers_Base
    {
        private static void Pause()
        {
            Thread.Sleep(1);
        }

        private Task Later() => Task.Delay(1);

        private void PauseIndirectly()
        {
            Pause();
        }

        private void GoRound(int times)
        {
            if (times > 0) { GoRound(times - 1); }
        }

        [TestMethod]
        public void CallsAHelper()
        {
            Pause();
        }

        [TestMethod]
        public async Task CallsAnAsyncHelper()
        {
            await Later();
        }

        [TestMethod]
        public void CallsThroughAnotherHelper()
        {
            PauseIndirectly();
        }

        [TestMethod]
        public void CallsAHelperOfTheBaseClass()
        {
            PauseInTheBase();
        }

        [TestMethod]
        public void PassesAHelperOn()
        {
            new System.Action(Pause)();
        }

        [TestMethod]
        public void CallsWhatDoesNotSleepOrIsNotAHelper()
        {
            GoRound(1);
            SleepyTest_Helpers_Other.Pause();
            Assert.AreEqual("Pause", nameof(Pause));
        }

        [TestMethod]
        public void CallsALocalFunction()
        {
            Wait();

            void Wait() => Thread.Sleep(1);
        }
    }
}