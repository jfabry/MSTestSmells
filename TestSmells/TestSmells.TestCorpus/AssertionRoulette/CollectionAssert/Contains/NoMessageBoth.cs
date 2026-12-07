using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_CollectionAssert_Contains_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            int[] a = {1, 2, 3};
            int b = 2;
            CollectionAssert.Contains(a, b);

            int[] c = {1, 2, 3};
            int d = 4;
            CollectionAssert.Contains(c, d);
        }
    }
}