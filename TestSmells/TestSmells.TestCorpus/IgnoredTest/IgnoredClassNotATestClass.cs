using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [Ignore]
    public class IgnoredTest_IgnoredClassNotATestClass
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, 1);
        }
    }
}