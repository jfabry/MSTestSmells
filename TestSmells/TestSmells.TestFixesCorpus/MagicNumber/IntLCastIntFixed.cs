using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnitTest
    {
        [TestMethod]
        public void TestMethod()
        {
            int b = 1;
            const int expectedB = (int)1;
            Assert.AreEqual(expectedB, b);
        }
    }
}