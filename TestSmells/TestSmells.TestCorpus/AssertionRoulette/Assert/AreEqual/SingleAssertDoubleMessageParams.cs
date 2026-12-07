using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_AreEqual_SingleAssertDoubleMessageParams
    {
        [TestMethod]
        public void TestMethod()
        {
            double a = 1d;
            double b = 2d;
            Assert.AreEqual(a, b, 0.1, "Expected a, actual b");
        }
    }
}