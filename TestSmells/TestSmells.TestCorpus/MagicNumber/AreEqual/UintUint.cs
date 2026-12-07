using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_UintUint
    {
        [TestMethod]
        public void TestMethod()
        {
            uint a = 1;
            uint b = 2;
            Assert.AreEqual(a, b);
        }
    }
}