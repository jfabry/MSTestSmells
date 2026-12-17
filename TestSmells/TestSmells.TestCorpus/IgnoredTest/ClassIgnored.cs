using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass, Ignore]
    public class IgnoredTest_ClassIgnored
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, 1);
        }

        [TestMethod]
        public void TestMethod2()
        {
            Assert.AreEqual(2, 2);
        }

        public void Helper()
        {
        }
    }
}