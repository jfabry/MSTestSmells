using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UlongLUlong
    {
        [TestMethod]
        public void TestMethod()
        {
            ulong b = 1;
            Assert.AreNotEqual(1ul, b);
        }
    }
}