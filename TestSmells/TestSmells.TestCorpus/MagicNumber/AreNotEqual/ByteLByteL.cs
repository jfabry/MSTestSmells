using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_ByteLByteL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual((byte)1, (byte)2);
        }
    }
}