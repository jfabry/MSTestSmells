using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_LongLong
    {
        [TestMethod]
        public void TestMethod()
        {
            long a = 1;
            long b = 2;
            Assert.AreNotEqual(a, b);
        }
    }
}