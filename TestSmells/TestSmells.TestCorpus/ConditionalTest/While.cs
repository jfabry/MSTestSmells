using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_While
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();
            while (a.Count > 1)
            {
                Assert.AreEqual(b, a);
            }
        }
    }
}