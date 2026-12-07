using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_IntLInt
    {
        [TestMethod]
        public void TestMethod()
        {
            int b = 1;
            Assert.AreNotEqual(1, b);
        }
    }
}