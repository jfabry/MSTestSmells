using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_ShortLShort
    {
        [TestMethod]
        public void TestMethod()
        {
            short b = 1;
            Assert.AreNotEqual((short)1, b);
        }
    }
}