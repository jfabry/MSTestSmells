using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_ByteByteL
    {
        [TestMethod]
        public void TestMethod()
        {
            byte a = 1;
            Assert.AreNotEqual(a, (byte)2);
        }
    }
}