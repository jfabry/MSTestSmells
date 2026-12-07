using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_NintLNintL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual((nint)1, (nint)2);
        }
    }
}