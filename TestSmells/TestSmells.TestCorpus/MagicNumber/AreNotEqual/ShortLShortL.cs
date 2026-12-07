using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_ShortLShortL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual((short)1, (short)2);
        }
    }
}