using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NullableCondition
    {
        [TestMethod]
        public void TestMethod1()
        {
            bool? unknown = null;
            Assert.IsTrue(null);
            Assert.IsFalse(null);
            Assert.IsTrue((bool?)false);
            Assert.IsFalse((bool?)true);
            Assert.IsTrue((bool?)true);
            Assert.IsFalse((bool?)false);
            Assert.IsTrue(unknown);
        }
    }
}