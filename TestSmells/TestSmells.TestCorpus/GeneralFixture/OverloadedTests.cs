using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_OverloadedTests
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
        public void Same()
        {
            Assert.AreEqual(1, field_num1);
        }

        [DataTestMethod]
        [DataRow(2)]
        public void Same(int other)
        {
            Assert.AreEqual(2, field_num2);
        }
    }
}
