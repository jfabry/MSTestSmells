using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace Corpus
{
    [TestClass]
    public class EagerTest_SystemCallsAreTransparent
    {
        // All() and ToString() are System methods, so they are not methods under test, but what is inside them is:
        // Check in the lambda and Run at the start of the chain. Two methods are checked.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_SystemCallsAreTransparent_Calc();
            var items = new List<int> { 1, 2 };

            Assert.IsTrue(items.All(i => c.Check(i)));
            Assert.AreEqual(1, c.Run().ToString().Length);
        }
    }

    public class EagerTest_SystemCallsAreTransparent_Calc
    {
        public bool Check(int i) => i > 0;
        public int Run() => 7;
    }
}