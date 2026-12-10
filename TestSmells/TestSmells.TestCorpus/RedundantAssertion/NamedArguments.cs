using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_NamedArguments
    {
        [TestMethod]
        public void TestMethod1()
        {
            var x = 1;
            Assert.AreEqual(expected: x, actual: x);
        }
    }
}
