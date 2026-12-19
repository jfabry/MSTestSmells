using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_HelperIsNotFollowed
    {
        private static void Pause()
        {
            Thread.Sleep(1);
        }

        // The sleep is in the helper, not in the test: it is not seen
        [TestMethod]
        public void CallsAHelperThatSleeps()
        {
            Pause();
        }
    }
}