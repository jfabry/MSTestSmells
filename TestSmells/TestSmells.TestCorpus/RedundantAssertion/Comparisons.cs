using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_Comparisons
    {
        private int f = 1;

        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var o = new object();
            var s = "text";
            CollectionAssert.IsNotSubsetOf(a, a);
            CollectionAssert.AreEquivalent(a, a);
            CollectionAssert.AreNotEquivalent(a, a);
            CollectionAssert.AreEqual(a, a);
            CollectionAssert.AreNotEqual(a, a);
            StringAssert.StartsWith(s, s);
            StringAssert.EndsWith(s, s);
            Assert.AreSame(o, o);
            Assert.AreNotSame(o, o);
            Assert.AreEqual(1.0, 1.0, 0.1);
            Assert.AreEqual(s, s, true);
            Assert.AreEqual(this.f, f);
            Assert.AreEqual(f, f, "message");
        }

        [TestMethod]
        public void TestMethod2()
        {
            var a = new List<int>();
            var b = new List<int>();
            var o = new object();
            CollectionAssert.AreEquivalent(a, b);
            CollectionAssert.AreEqual(a, new List<int>());
            Assert.AreSame(o, new object());
            Assert.AreEqual(1.0, 2.0, 0.1);
            Assert.AreEqual(Next(), Next());
            Assert.AreEqual(f++, f++);
            Assert.AreEqual(System.Guid.NewGuid(), System.Guid.NewGuid());
        }

        private int Next() => ++f;
    }
}