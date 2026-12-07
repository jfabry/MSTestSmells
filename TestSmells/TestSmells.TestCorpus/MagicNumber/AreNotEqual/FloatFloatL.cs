using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_FloatFloatL
    {
        [TestMethod]
        public void TestMethod()
        {
            float a = 1.5F;
            Assert.AreNotEqual(a, 2.5F, 0.2);
        }
    }
}