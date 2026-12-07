using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_UshortUshortL
    {
        [TestMethod]
        public void TestMethod()
        {
            ushort a = 1;
            Assert.AreEqual(a, (ushort)2);
        }
    }
}