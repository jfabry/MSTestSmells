using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_NintNint
    {
        [TestMethod]
        public void TestMethod()
        {
            nint a = 1;
            nint b = 2;
            Assert.AreNotEqual(a, b);
        }
    }
}