using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnitTest
    {
        [TestMethod]
        public void TestMethod()
        {
            int a = 5;
            int expectedA = a;
            Assert.IsTrue(a > 1 && a < 10);
            Assert.IsFalse(a.Equals(7));
        }
    }
}