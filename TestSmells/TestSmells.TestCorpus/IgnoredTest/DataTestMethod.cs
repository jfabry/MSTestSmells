using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class IgnoredTest_DataTestMethod
    {
        [DataTestMethod]
        [DataRow(1)]
        [Ignore]
        public void TestMethod1(int value)
        {
            Assert.AreEqual(1, value);
        }
    }

    [TestClass]
    [Ignore]
    public class IgnoredTest_DataTestMethod_ClassIgnored
    {
        [DataTestMethod]
        [DataRow(1)]
        public void TestMethod1(int value)
        {
            Assert.AreEqual(1, value);
        }
    }
}