using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_DoubleDouble
    {
        [TestMethod]
        public void TestMethod()
        {
            double a = 1.5;
            double b = 2.5;
            Assert.AreNotEqual(a, b, 0.2);
        }
    }
}