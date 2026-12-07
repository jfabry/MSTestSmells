using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_AreSame_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            object a = 1;
            object b = 2;
            Assert.AreSame(a, b, "Expected a, actual b");

            object c = 1;
            object d = 2;
            Assert.AreSame(c, d, "Expected c, actual d");
        }
    }
}