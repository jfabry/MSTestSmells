using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_IsTrue_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            bool a = true;
            Assert.IsTrue(a, "Expected a, actual b");

            bool c = true;
            Assert.IsTrue(c, "Expected c, actual d");
        }
    }
}