using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UshortLUshortL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual((ushort)1, (ushort)2);
        }
    }
}