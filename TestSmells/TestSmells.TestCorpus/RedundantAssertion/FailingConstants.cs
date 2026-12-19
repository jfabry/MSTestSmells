using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_FailingConstants
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(false);
            Assert.IsFalse(true);
            Assert.IsNotNull(null);
            Assert.IsNull("text");
        }
    }
}