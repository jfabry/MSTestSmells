using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_AreNotEqual
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            Assert.AreNotEqual(a, a);
        }
    }
}