using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_CollectionAssert_AreNotEquivalent_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            int[] a = {1, 2, 3};
            int[] b = {2, 3, 4};
            CollectionAssert.AreNotEquivalent(a, b);

            int[] c = {1, 2, 3};
            int[] d = {2, 3, 4};
            CollectionAssert.AreNotEquivalent(c, d);
        }
    }
}