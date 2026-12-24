using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnitTest
    {
        [TestMethod]
        public void TestMethod()
        {
            float b = 1f;
            const float expectedB = 1f;
            Assert.AreEqual(expectedB, b);
        }
    }
}