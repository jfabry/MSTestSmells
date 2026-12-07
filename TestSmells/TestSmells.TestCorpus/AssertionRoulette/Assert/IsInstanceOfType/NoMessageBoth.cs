using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_IsInstanceOfType_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            object a = 1;
            Assert.IsInstanceOfType(a, typeof(int));

            object c = 1;
            Assert.IsInstanceOfType(c, typeof(int));
        }
    }
}