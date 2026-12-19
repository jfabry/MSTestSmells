using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static System.Threading.Tasks.Task;
using static System.Threading.Thread;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            Action pause = () => System.Threading.Thread.Sleep(1);
            void Later() { System.Threading.Thread.Sleep(1); }
            pause();
            Later();
        }

        [TestMethod]
        public void UsingStaticSleep()
        {
            Sleep(1);
        }

        [TestMethod]
        public async Task UsingStaticDelay()
        {
            await Delay(1);
        }
    }
}