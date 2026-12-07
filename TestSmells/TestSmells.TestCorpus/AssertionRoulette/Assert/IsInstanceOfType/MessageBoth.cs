using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_IsInstanceOfType_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            object a = 1;
            Assert.IsInstanceOfType(a, typeof(int), "Expected a, actual typeof(int)");

            object c = 1;
            Assert.IsInstanceOfType(c, typeof(int), "Expected c, actual typeof(int)");
        }
    }
}