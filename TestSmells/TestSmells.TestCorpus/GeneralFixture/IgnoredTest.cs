using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_IgnoredTest
    {
        private int field_num1;
        private int field_num2;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
            field_num2 = 2;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, field_num1);
        }

        [TestMethod]
        [Ignore]
        public void TestMethod2()
        {
            Assert.IsTrue(true);
        }
    }
}