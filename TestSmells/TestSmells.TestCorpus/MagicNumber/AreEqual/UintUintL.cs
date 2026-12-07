using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_UintUintL
    {
        [TestMethod]
        public void TestMethod()
        {
            uint a = 1;
            Assert.AreEqual(a, 2u);
        }
    }
}