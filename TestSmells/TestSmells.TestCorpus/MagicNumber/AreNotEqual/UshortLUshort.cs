using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UshortLUshort
    {
        [TestMethod]
        public void TestMethod()
        {
            ushort b = 1;
            Assert.AreNotEqual((ushort)1, b);
        }
    }
}