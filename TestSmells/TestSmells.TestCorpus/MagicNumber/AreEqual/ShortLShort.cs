using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_ShortLShort
    {
        [TestMethod]
        public void TestMethod()
        {
            short b = 1;
            Assert.AreEqual((short)1, b);
        }
    }
}