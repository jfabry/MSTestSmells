using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_SbyteSbyte
    {
        [TestMethod]
        public void TestMethod()
        {
            sbyte a = 1;
            sbyte b = 2;
            Assert.AreNotEqual(a, b);
        }
    }
}