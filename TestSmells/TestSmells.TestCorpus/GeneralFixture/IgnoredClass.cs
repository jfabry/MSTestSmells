using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    [Ignore]
    public class GeneralFixture_IgnoredClass
    {
        private int field_num1;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(true);
        }
    }
}