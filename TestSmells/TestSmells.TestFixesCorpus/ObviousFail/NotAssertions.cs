using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NotAssertions
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var o = new object();
            Assert.AreNotEqual(a, a);
            Assert.AreNotEqual(a, a, "with a message");
            Assert.AreNotEqual(1.0, 1.0, 0.1, "{0} and a delta", 1);
            Assert.AreNotSame(message: "named", actual: o, notExpected: o);
            Assert.AreNotEqual<int>(1, 1);
            CollectionAssert.AreNotEqual(a, a);
            CollectionAssert.IsNotSubsetOf(a, a, "collection");
            Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AreNotEquivalent(a, a);
            Assert.AreSame(1, 1, "boxed");
        }
    }
}