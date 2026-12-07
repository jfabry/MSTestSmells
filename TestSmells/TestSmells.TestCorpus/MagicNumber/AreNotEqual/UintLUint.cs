using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UintLUint
    {
        [TestMethod]
        public void TestMethod()
        {
            uint b = 1;
            Assert.AreNotEqual(1u, b);
        }
    }
}