using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NamedConditionAfterMessage
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsFalse(message: "x", condition: true);
        }
    }
}
