using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_ByteLByte
    {
        [TestMethod]
        public void TestMethod()
        {
            byte b = 1;
            Assert.AreEqual((byte)1, b);
        }
    }
}