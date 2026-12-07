using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_LongLLongL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual(1l, 2l);
        }
    }
}