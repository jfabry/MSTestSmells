using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_Inconclusive_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.Inconclusive();

            
            Assert.Inconclusive();
        }
    }
}