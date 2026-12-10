using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_ParenthesizedFalse
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue((false));
        }
    }
}
