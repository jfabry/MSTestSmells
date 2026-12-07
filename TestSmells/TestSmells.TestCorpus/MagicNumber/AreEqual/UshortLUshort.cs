using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_UshortLUshort
    {
        [TestMethod]
        public void TestMethod()
        {
            ushort b = 1;
            Assert.AreEqual((ushort)1, b);
        }
    }
}