using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_CompoundAssignment
    {
        // x is set by x += c.Run(), so the first assertion checks Run. The other method checked is Check.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_CompoundAssignment_Calc();

            var x = 0;
            x += c.Run();

            Assert.AreEqual(1, x);
            Assert.IsTrue(c.Check());
        }
    }

    public class EagerTest_CompoundAssignment_Calc
    {
        public int Run() => 1;
        public bool Check() => true;
    }
}