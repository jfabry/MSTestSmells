using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_Inconclusive_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.Inconclusive("Expected a, actual b");

            
            Assert.Inconclusive("Expected c, actual d");
        }
    }
}