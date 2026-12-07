using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_SbyteLSbyteL
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.AreNotEqual((sbyte)1, (sbyte)2);
        }
    }
}