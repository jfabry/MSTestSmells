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
            const double delta = 0.5;
            Assert.AreEqual(a, a, delta);
            const int element = 1;
            CollectionAssert.Contains(ids, element);
        }
    }
}