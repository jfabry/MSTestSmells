using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_DoubleLDoubleL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual(1.5d, 2.5d, 0.2);
        }
    }
}