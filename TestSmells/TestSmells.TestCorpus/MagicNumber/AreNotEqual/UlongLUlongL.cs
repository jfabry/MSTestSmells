using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_UlongLUlongL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual(1ul, 2ul);
        }
    }
}