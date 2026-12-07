using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_IntIntL
    {
        [TestMethod]
        public void TestMethod()
        {
            int a = 1;
            Assert.AreNotEqual(a, 2);
        }
    }
}