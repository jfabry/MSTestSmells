using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_Fail_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            
            Assert.Fail();

            
            Assert.Fail();
        }
    }
}