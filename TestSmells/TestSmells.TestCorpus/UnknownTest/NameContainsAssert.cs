using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_NameContainsAssert
    {
        private static void AssertValid() { }

        private static int GetAssertionCount() { return 0; }

        private static void CHECKASSERTIONS() { }

        // Only the name is looked at, in any case: all three tests count as having an assertion
        [TestMethod]
        public void StartsWithAssert()
        {
            AssertValid();
        }

        [TestMethod]
        public void IsAQuery()
        {
            GetAssertionCount();
        }

        [TestMethod]
        public void AnyCase()
        {
            CHECKASSERTIONS();
        }
    }
}