using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_LongLLong
    {
        [TestMethod]
        public void TestMethod()
        {
            long b = 1;
            Assert.AreNotEqual(1l, b);
        }
    }
}