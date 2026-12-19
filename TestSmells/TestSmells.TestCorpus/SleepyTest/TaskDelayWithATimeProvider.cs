using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_TaskDelayWithATimeProvider
    {
        // The overloads that take a TimeProvider are not reported: with a fake clock they do not wait for real
        [TestMethod]
        public async Task WithATimeProvider()
        {
            await Task.Delay(TimeSpan.FromMilliseconds(1), TimeProvider.System);
        }

        [TestMethod]
        public async Task WithATimeProviderAndAToken()
        {
            await Task.Delay(TimeSpan.FromMilliseconds(1), TimeProvider.System, CancellationToken.None);
        }
    }
}