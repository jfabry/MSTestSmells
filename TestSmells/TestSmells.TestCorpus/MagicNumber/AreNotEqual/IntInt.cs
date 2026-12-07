using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_IntInt
    {
        [TestMethod]
        public void TestMethod()
        {
            int a = 1;
            int b = 2;
            Assert.AreNotEqual(a, b);
        }
    }
}