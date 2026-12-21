using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_IdenticalArguments
    {
        private int f = 1;

        // The assertions that want two different values, given the same one twice
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var o = new object();
            var s = "text";
            CollectionAssert.IsNotSubsetOf(a, a);
            CollectionAssert.AreNotEquivalent(a, a);
            CollectionAssert.AreNotEqual(a, a);
            Assert.AreNotSame(o, o);
            Assert.AreNotSame(s, s);
            Assert.AreNotEqual(1.0, 1.0, 0.1);
            Assert.AreNotEqual(s, s, true);
            Assert.AreNotEqual(this.f, f);
            Assert.AreNotEqual(f, f, "message");
            Assert.AreNotEqual(notExpected: a, actual: a);
        }

        // Not the same value twice, or not a test of that: a different value, a call, a creation, `f++`, a property, a new Guid, and
        // the values that are boxed into a new object for every argument, so that AreNotSame passes
        [TestMethod]
        public void TestMethod2()
        {
            var a = new List<int>();
            var b = new List<int>();
            var o = new object();
            var i = 1;
            int? n = 1;
            CollectionAssert.AreNotEquivalent(a, b);
            Assert.AreNotEqual(a, new List<int>());
            Assert.AreNotSame(o, new object());
            Assert.AreNotEqual(1.0, 2.0, 0.1);
            Assert.AreNotEqual(Next(), Next());
            Assert.AreNotEqual(f++, f++);
            Assert.AreNotEqual(a.Count, a.Count);
            Assert.AreNotEqual(System.Guid.NewGuid(), System.Guid.NewGuid());
            Assert.AreNotSame(i, i);
            Assert.AreNotSame(n, n);
            Assert.AreNotSame(1, 1);
            Assert.AreNotSame((object)i, (object)i);
        }

        private int Next() => ++f;
    }
}