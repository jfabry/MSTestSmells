using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_UlongLUlong
    {
        [TestMethod]
        public void TestMethod()
        {
            ulong b = 1;
            Assert.AreEqual(1ul, b);
        }
    }
}