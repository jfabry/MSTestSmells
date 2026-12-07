using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_NintLNint
    {
        [TestMethod]
        public void TestMethod()
        {
            nint b = 1;
            Assert.AreEqual((nint)1, b);
        }
    }
}