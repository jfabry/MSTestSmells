using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_DoubleDoubleL
    {
        [TestMethod]
        public void TestMethod()
        {
            double a = 1.5;
            Assert.AreNotEqual(a, 2.5d, 0.2);
        }
    }
}