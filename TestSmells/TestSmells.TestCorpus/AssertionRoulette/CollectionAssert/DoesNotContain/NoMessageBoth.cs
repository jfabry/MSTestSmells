using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_CollectionAssert_DoesNotContain_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            int[] a = {1, 2, 3};
            int b = 2;
            CollectionAssert.DoesNotContain(a, b);

            int[] c = {1, 2, 3};
            int d = 4;
            CollectionAssert.DoesNotContain(c, d);
        }
    }
}