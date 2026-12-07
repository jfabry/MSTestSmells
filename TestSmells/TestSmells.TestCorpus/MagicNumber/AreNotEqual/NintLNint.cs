using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_NintLNint
    {
        [TestMethod]
        public void TestMethod()
        {
            nint b = 1;
            Assert.AreNotEqual((nint)1, b);
        }
    }
}