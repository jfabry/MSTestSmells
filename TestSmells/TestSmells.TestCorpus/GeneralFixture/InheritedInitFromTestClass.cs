using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_InheritedInitFromTestClass_Base
    {
        protected int field_num1;
        protected int field_num2;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
            field_num2 = 2;
        }

        [TestMethod]
        public void BaseTest()
        {
            Assert.AreEqual(1, field_num1);
        }
    }

    [TestClass]
    public class GeneralFixture_InheritedInitFromTestClass : GeneralFixture_InheritedInitFromTestClass_Base
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, field_num1);
        }
    }
}