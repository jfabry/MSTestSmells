using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_ShortShortL
    {
        [TestMethod]
        public void TestMethod()
        {
            short a = 1;
            Assert.AreNotEqual(a, (short)2);
        }
    }
}