using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_IsNull_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            object a = 1;
            Assert.IsNull(a, "Expected a, actual b");

            object c = 1;
            Assert.IsNull(c, "Expected c, actual d");
        }
    }
}