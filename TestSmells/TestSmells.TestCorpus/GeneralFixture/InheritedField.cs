using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public class GeneralFixture_InheritedField_Base
    {
        protected int field_num1;
    }

    [TestClass]
    public class GeneralFixture_InheritedField : GeneralFixture_InheritedField_Base
    {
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
            Assert.AreEqual(2, field_num2);
        }

        [TestMethod]
        public void TestMethod2()
        {
            Assert.AreEqual(1, field_num1);
        }
    }
}
