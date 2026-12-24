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
            const int expectedA = 2;
            if (a > 1) Assert.AreEqual(expectedA, a);
        }
    }
}