using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_DeconstructionAndOut
    {
        // a comes out of Pair(), by deconstruction. The other method checked is Check.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_DeconstructionAndOut_Calc();

            var (a, _) = c.Pair();

            Assert.AreEqual(1, a);
            Assert.IsTrue(c.Check());
        }

        // n comes out of TryGet(), as an out argument. The other method checked is Check.
        [TestMethod]
        public void TestMethod2()
        {
            var c = new EagerTest_DeconstructionAndOut_Calc();

            c.TryGet(out var n);

            Assert.AreEqual(1, n);
            Assert.IsTrue(c.Check());
        }
    }

    public class EagerTest_DeconstructionAndOut_Calc
    {
        public (int, int) Pair() => (1, 2);
        public bool TryGet(out int n) { n = 1; return true; }
        public bool Check() => true;
    }
}