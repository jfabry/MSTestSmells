using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_BoxedNullsAndDeltas
    {
        // They pass: a value of a value type is boxed into a new object for each argument, so it is never the same one (AreNotSame), null
        // is equal to itself, and a delta that is not negative leaves a value that is no NaN equal to itself.
        [TestMethod]
        public void TestMethod1()
        {
            var i = 1;
            long l = 1;
            Assert.AreNotSame(i, i);
            Assert.AreNotSame(1, 1);
            Assert.AreEqual((object)null, (object)null);
            CollectionAssert.AreEqual(null, null);
            CollectionAssert.AreEquivalent(null, null);
            Assert.AreEqual(1.0, 1.0, 0);
            Assert.AreEqual(1.5f, 1.5f, 0.1f);
            Assert.AreEqual(l, l, 1L);
            Assert.AreEqual(1.5m, 1.5m, 0.1m);
            void Boxes<T>(T t) where T : struct { Assert.AreNotSame(t, t); }
            Boxes(1);
        }

        // They do not (or not for certain): AreSame of a value type fails (ObviousFail's), and AreNotSame and AreSame of a Nullable or a
        // type parameter without a constraint can be either (a null int? is boxed to null, the same reference as null); a null value fails
        // for these StringAssert and CollectionAssert methods; a NaN or a negative delta makes AreEqual fail, and a double or float that
        // is not a constant can be a NaN.
        [TestMethod]
        public void TestMethod2()
        {
            int? n = null;
            var i = 1;
            var d = 1.5;
            var f = 1.5f;
            var nan = double.NaN;
            Assert.AreSame(i, i);
            Assert.AreSame(1, 1);
            Assert.AreSame(n, n);
            Assert.AreNotSame(n, n);
            void Unconstrained<T>(T t) { Assert.AreSame(t, t); Assert.AreNotSame(t, t); }
            Unconstrained(1);
            StringAssert.Contains(null, null);
            StringAssert.StartsWith(null, null);
            StringAssert.EndsWith(null, null);
            CollectionAssert.IsSubsetOf(null, null);
            Assert.AreEqual(d, d, 0.1);
            Assert.AreEqual(f, f, 0.1f);
            Assert.AreEqual(nan, nan, 0.1);
            Assert.AreEqual(double.NaN, double.NaN, 0.1);
            Assert.AreEqual(1.0, 1.0, -1.0);
            Assert.AreEqual(1L, 1L, -1L);
            Assert.AreEqual(1.5m, 1.5m, -0.1m);
            Assert.AreEqual(1.0, 1.0, d);
        }
    }
}