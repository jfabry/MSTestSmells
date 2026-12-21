using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_BoxedValuesAndDeltas
    {
        // They fail: AreSame of a value of a value type (each argument is boxed into a new object, so the two are never the same one), and
        // the delta overloads of AreNotEqual with a delta that is not negative and values that are no NaN.
        [TestMethod]
        public void TestMethod1()
        {
            var i = 1;
            long l = 1;
            Assert.AreSame(i, i);
            Assert.AreSame(1, 1);
            Assert.AreSame(1, 1, "with a message");
            Assert.AreNotEqual(1.0, 1.0, 0);
            Assert.AreNotEqual(1.5f, 1.5f, 0.1f);
            Assert.AreNotEqual(l, l, 1L);
            Assert.AreNotEqual(1.5m, 1.5m, 0.1m);
            void Boxes<T>(T t) where T : struct { Assert.AreSame(t, t); }
            Boxes(1);
        }

        // They do not (or not for certain): AreSame of a reference passes (RedundantAssertion's), and AreSame and AreNotSame of a Nullable
        // or of a type parameter without a constraint can be either (a null int? is boxed to null, the same reference as null); AreNotEqual
        // with a NaN or a negative delta passes, and a double or float that is not a constant can be a NaN.
        [TestMethod]
        public void TestMethod2()
        {
            var o = new object();
            int? n = null;
            var d = 1.5;
            var f = 1.5f;
            var nan = double.NaN;
            Assert.AreSame(o, o);
            Assert.AreSame(n, n);
            Assert.AreNotSame(n, n);
            void Unconstrained<T>(T t) { Assert.AreSame(t, t); Assert.AreNotSame(t, t); }
            Unconstrained(1);
            Assert.AreNotEqual(d, d, 0.1);
            Assert.AreNotEqual(f, f, 0.1f);
            Assert.AreNotEqual(nan, nan, 0.1);
            Assert.AreNotEqual(double.NaN, double.NaN, 0.1);
            Assert.AreNotEqual(1.0, 1.0, -1.0);
            Assert.AreNotEqual(1L, 1L, -1L);
            Assert.AreNotEqual(1.5m, 1.5m, -0.1m);
            Assert.AreNotEqual(1.0, 1.0, d);
        }
    }
}