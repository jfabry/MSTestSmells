using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;
using System.Threading.Tasks;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_SetupAndCleanup
    {
        [ClassCleanup]
        public static void ClassDone()
        {
            Thread.Sleep(1);
        }

        [TestInitialize]
        public void Init()
        {
            Thread.Sleep(1);
        }

        [TestCleanup]
        public void Done()
        {
            Task.Delay(1).Wait();
        }

        [TestMethod]
        public void Test()
        {
            Thread.Sleep(1);
        }
    }
}