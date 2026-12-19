using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_TaskDelay
    {
        [TestMethod]
        public async Task Awaited()
        {
            await Task.Delay(1);
        }

        [TestMethod]
        public void Waited()
        {
            Task.Delay(TimeSpan.FromMilliseconds(1)).Wait();
        }

        [TestMethod]
        public async Task WithACancellationToken()
        {
            await Task.Delay(1, CancellationToken.None);
        }

        [TestMethod]
        public async Task InALambda()
        {
            await Task.Run(async () => await Task.Delay(1));
        }
    }
}