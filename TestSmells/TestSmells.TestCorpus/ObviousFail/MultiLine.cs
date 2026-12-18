using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_MultiLine
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(false,
                "multi");
            Assert.IsFalse(true, // why
                "commented");
        }
    }
}