using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_ConstantExpression
    {
        private const bool Disabled = false;

        [TestMethod]
        public void TestMethod1()
        {
            var x = 2;
            Assert.IsTrue(1 > 2);
            Assert.IsFalse(!false);
            Assert.IsTrue(Disabled);
            Assert.IsTrue(true);
            Assert.IsFalse(false);
            Assert.IsTrue(x > 1);
        }
    }
}