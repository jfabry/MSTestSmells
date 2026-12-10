using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_ParenthesizedCondition
    {
        [TestMethod]
        public void TestMethod1()
        {
            var x = 2;
            Assert.IsTrue((x > 1));
        }
    }
}
