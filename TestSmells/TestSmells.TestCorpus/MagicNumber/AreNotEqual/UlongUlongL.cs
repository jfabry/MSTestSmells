using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UlongUlongL
    {
        [TestMethod]
        public void TestMethod()
        {
            ulong a = 1;
            Assert.AreNotEqual(a, 2ul);
        }
    }
}