using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_UlongUlongL
    {
        [TestMethod]
        public void TestMethod()
        {
            ulong a = 1;
            Assert.AreEqual(a, 2ul);
        }
    }
}