using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_IsFalse_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            bool a = true;
            Assert.IsFalse(a);

            bool c = true;
            Assert.IsFalse(c);
        }
    }
}