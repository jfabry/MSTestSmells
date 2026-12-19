using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_Directive
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = 1;
#if true
            Assert.AreEqual(a, a);
#endif
        }
    }
}