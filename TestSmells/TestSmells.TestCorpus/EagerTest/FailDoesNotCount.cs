using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_FailDoesNotCount
    {
        // One assertion checks a value, and there are two methods in it. Fail checks nothing, so it is not a second assertion.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_FailDoesNotCount_Calc();

            Assert.IsTrue(c.IsValid() && c.IsReady());
            if (!c.IsValid()) { Assert.Fail("invalid"); }
        }
    }

    public class EagerTest_FailDoesNotCount_Calc
    {
        public bool IsValid() => true;
        public bool IsReady() => true;
    }
}