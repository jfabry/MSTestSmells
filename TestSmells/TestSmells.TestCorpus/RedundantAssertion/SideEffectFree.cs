using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_SideEffectFree
    {
        private int field = 1;

        [TestMethod]
        public void TestMethod1()
        {
            var x = 1;
            var a = new List<int>();
            var items = new int[3];
            Assert.AreEqual(field, this.field);
            Assert.AreEqual(x, (object)x);
            Assert.AreEqual(x + 1, x + 1);
            Assert.AreEqual(items[0], items[0]);
            Assert.AreEqual(typeof(int), typeof(int));
            Assert.AreEqual(x > 1 ? 2 : 3, x > 1 ? 2 : 3);
            Assert.AreEqual(1, 2 - 1);
            CollectionAssert.IsSubsetOf(a, a);
            Assert.AreEqual((x) + 1, (x + 1));
        }
    }
}