using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_SimpleSleepyTest
    {

        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();
            Thread.Sleep(1000);
            Assert.AreEqual(b, a);

        }
    }
}