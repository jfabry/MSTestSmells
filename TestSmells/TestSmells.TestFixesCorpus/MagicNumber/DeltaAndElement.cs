using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnitTest
    {
        [TestMethod]
        public void TestMethod()
        {
            double a = 5.0;
            int[] ids = { 1 };
            Assert.AreEqual(a, a, 0.5);
            CollectionAssert.Contains(ids, 1);
        }
    }
}