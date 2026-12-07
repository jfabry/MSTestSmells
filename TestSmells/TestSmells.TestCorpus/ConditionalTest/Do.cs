using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_Do
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();
            do
            {
                Assert.AreEqual(b, a);
            } while (a.Count > 0);

        }
    }
}