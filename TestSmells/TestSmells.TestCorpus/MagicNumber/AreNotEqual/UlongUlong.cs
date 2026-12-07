using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UlongUlong
    {
        [TestMethod]
        public void TestMethod()
        {
            ulong a = 1;
            ulong b = 2;
            Assert.AreNotEqual(a, b);
        }
    }
}