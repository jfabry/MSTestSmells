using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_ShortShort
    {
        [TestMethod]
        public void TestMethod()
        {
            short a = 1;
            short b = 2;
            Assert.AreNotEqual(a, b);
        }
    }
}