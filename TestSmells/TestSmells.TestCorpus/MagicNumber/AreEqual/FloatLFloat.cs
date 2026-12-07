using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_FloatLFloat
    {
        [TestMethod]
        public void TestMethod()
        {
            float b = 2.5F;
            Assert.AreEqual(1.5F, b, 0.2);
        }
    }
}