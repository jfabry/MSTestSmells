using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_ThrowsExceptionAsync_MessageBoth
    {
        public static async Task asyncMethod()
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    Console.WriteLine(" Method 1");
                    // Do something
                    Task.Delay(100).Wait();
                }
            });
        }
        [TestMethod]
        public void TestMethod()
        {
            var a = new List<int>();
            Assert.ThrowsExceptionAsync<ArgumentNullException>(asyncMethod, "Exception");

            var c = new List<int>();
            Assert.ThrowsExceptionAsync<ArgumentNullException>(asyncMethod, "Exception");
        }
    }
}