using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_DynamicAssertion
    {

        [TestMethod]
        public void TestMethod1()
        {
            dynamic d = 1;
            Assert.AreEqual(1, d);
            Assert.AreEqual(1, d);
        }
    }
}