using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_SbyteSbyte
    {
        [TestMethod]
        public void TestMethod()
        {
            sbyte a = 1;
            sbyte b = 2;
            Assert.AreEqual(a, b);
        }
    }
}