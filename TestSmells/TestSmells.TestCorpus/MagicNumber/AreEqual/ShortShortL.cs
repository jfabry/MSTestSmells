using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_ShortShortL
    {
        [TestMethod]
        public void TestMethod()
        {
            short a = 1;
            Assert.AreEqual(a, (short)2);
        }
    }
}