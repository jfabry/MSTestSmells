using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_EmbeddedStatement
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = 1;
            if (a > 0)
                Assert.AreEqual(a, a);
        }
    }
}