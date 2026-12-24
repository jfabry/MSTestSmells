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
            const int expectedA1 = 1;
            const int expectedA2 = 10;
            Assert.IsTrue(a > expectedA1 && a < expectedA2);
            const int expectedA3 = 7;
            Assert.IsFalse(a.Equals(expectedA3));
        }
    }
}