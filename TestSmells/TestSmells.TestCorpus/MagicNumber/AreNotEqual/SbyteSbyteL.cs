using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_SbyteSbyteL
    {
        [TestMethod]
        public void TestMethod()
        {
            sbyte a = 1;
            Assert.AreNotEqual(a, (sbyte)2);
        }
    }
}