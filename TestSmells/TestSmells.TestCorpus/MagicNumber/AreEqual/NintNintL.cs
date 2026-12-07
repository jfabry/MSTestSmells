using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_NintNintL
    {
        [TestMethod]
        public void TestMethod()
        {
            nint a = 1;
            Assert.AreEqual(a, (nint)2);
        }
    }
}