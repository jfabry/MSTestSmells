using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NamedConditions
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.Fail(message: "first");
            Assert.Fail(message: "second");
            Assert.Fail(message: "third");
            Assert.Fail(message: "fourth {0}", parameters: new object[] { 4 });
        }
    }
}