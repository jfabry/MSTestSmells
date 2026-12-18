using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NamedConditions
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(condition: false, message: "first");
            Assert.IsFalse(message: "second", condition: true);
            Assert.IsTrue(false, message: "third");
            Assert.IsTrue(message: "fourth {0}", condition: false, parameters: new object[] { 4 });
        }
    }
}