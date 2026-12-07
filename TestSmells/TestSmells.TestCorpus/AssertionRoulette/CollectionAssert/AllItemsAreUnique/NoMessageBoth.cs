using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_CollectionAssert_AllItemsAreUnique_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            int[] a = {1, 2, 3};
            int[] b = {2, 3, 4};
            CollectionAssert.AllItemsAreUnique(a);

            int[] c = {1, 2, 3};
            int[] d = {2, 3, 4};
            CollectionAssert.AllItemsAreUnique(c);
        }
    }
}