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
            int expected = a;
            const int expected1 = 1;
            const int expected2 = 10;
            Assert.IsTrue(a > expected1 && a < expected2);
            const int expected3 = 7;
            Assert.IsFalse(a.Equals(expected3));
        }
    }
}