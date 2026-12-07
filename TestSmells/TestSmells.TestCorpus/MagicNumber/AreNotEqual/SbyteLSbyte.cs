using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_SbyteLSbyte
    {
        [TestMethod]
        public void TestMethod()
        {
            sbyte b = 1;
            Assert.AreNotEqual((sbyte)1, b);
        }
    }
}