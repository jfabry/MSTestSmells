using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_DoubleLDouble
    {
        [TestMethod]
        public void TestMethod()
        {
            double b = 2.5;
            Assert.AreNotEqual(1.5d, b, 0.2);
        }
    }
}