using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_TernaryChain
    {
        // The second ?: is the else branch of the first: one conditional expression
        [TestMethod]
        public void TestMethod1()
        {
            int x = 2;
            string y = x == 1 ? "a" : x == 2 ? "b" : "c";
            Assert.AreEqual("b", y);
        }
    }
}