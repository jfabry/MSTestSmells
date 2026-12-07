using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UintUintL
    {
        [TestMethod]
        public void TestMethod()
        {
            uint a = 1;
            Assert.AreNotEqual(a, 2u);
        }
    }
}