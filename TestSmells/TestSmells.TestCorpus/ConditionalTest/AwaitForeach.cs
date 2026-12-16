using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_AwaitForeach
    {
        // Like foreach, await foreach is not reported
        [TestMethod]
        public async Task TestMethod1()
        {
            await foreach (int i in Numbers())
            {
                Assert.IsTrue(i > 0);
            }
        }

        private static async IAsyncEnumerable<int> Numbers()
        {
            await Task.Yield();
            yield return 1;
        }
    }
}