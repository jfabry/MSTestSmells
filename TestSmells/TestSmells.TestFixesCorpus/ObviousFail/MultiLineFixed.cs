using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_MultiLine
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.Fail("multi");
            Assert.Fail("commented");
        }
    }
}