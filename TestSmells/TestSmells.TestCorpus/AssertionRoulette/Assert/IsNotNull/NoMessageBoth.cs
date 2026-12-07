using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_IsNotNull_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            object a = 1;
            Assert.IsNotNull(a);

            object c = 1;
            Assert.IsNotNull(c);
        }
    }
}