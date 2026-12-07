using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UintLUintL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual(1u, 2u);
        }
    }
}