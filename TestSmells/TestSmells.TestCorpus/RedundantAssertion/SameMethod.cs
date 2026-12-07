using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_SameMethod
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            Assert.AreEqual(a.ToArray(), a.ToArray());
        }
    }
}