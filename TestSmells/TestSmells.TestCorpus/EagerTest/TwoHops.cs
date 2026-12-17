using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_TwoHops
    {
        // The value checked first is Run() through two locals, r and s. The other method checked is Check.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_TwoHops_Calc();

            var r = c.Run();
            var s = r + 1;

            Assert.AreEqual(2, s);
            Assert.IsTrue(c.Check());
        }
    }

    public class EagerTest_TwoHops_Calc
    {
        public int Run() => 1;
        public bool Check() => true;
    }
}