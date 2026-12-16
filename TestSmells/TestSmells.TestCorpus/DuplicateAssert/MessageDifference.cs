using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_MessageDifference
    {
        // The same condition, once with and once without a message: still a duplicate.
        [TestMethod]
        public void TestMethod1()
        {
            object o = new object();
            int x = 1;
            Assert.IsNotNull(o);
            Assert.IsNotNull(o, "o should not be null");
            Assert.AreEqual(1, x);
            Assert.AreEqual(1, x, "x is {0}", x);
        }
    }
}