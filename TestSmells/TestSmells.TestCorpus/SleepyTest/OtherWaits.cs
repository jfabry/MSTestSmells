using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;
using System.Threading.Tasks;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_OtherWaits
    {
        // Waiting for a condition or an event returns as soon as it holds: that is what a sleep should be replaced with
        [TestMethod]
        public void WaitsForAConditionOrAnEvent()
        {
            SpinWait.SpinUntil(() => true, 1);
            new ManualResetEvent(true).WaitOne(1);
            Task.Run(() => { }).Wait(1);
            Thread.Yield();
            Thread.SpinWait(1);
        }

        [TestMethod]
        public async Task OtherMembersOfTask()
        {
            await Task.Yield();
            await Task.FromResult(1);
            await Task.CompletedTask;
        }
    }
}