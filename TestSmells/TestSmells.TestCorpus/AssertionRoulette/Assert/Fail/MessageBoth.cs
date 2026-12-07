using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_Fail_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.Fail("Expected a, actual b");

            
            Assert.Fail("Expected c, actual d");
        }
    }
}