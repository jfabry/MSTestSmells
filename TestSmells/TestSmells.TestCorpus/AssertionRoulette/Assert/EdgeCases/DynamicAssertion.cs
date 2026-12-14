using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_EdgeCases_DynamicAssertion
    {

        // The dynamic assertion counts as a second assertion, so the one before it is reported. Which overload the dynamic one
        // calls is only known at run time, so it cannot be judged and is not reported.
        [TestMethod]
        public void CountsAsAnAssertion()
        {
            dynamic d = 1;
            Assert.AreEqual(1, 1);
            Assert.AreEqual(1, d);
        }

        // Only dynamic assertions: none of them can be judged
        [TestMethod]
        public void OnlyDynamicAssertions()
        {
            dynamic d = 1;
            Assert.AreEqual(1, d);
            Assert.AreNotEqual(2, d);
        }
    }
}