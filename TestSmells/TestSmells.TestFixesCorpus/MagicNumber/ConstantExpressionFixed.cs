using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnitTest
    {
        [TestMethod]
        public void TestMethod()
        {
            int b = 10;
            const int expectedB = 5 * 2;
            Assert.AreEqual(expectedB, b);
        }
    }
}