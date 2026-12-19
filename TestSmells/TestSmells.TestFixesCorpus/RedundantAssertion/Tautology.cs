using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_Tautology
    {
        [TestMethod]
        public void TestMethod1()
        {
            var x = 2;
            Assert.IsTrue(true);
            Assert.IsNull(null);
            Assert.IsTrue(x > 1);
        }
    }
}