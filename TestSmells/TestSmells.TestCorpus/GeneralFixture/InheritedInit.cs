using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public abstract class GeneralFixture_InheritedInit_Base
    {
        protected int field_num1;
        protected int field_num2;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
            field_num2 = 2;
        }
    }

    [TestClass]
    public class GeneralFixture_InheritedInit : GeneralFixture_InheritedInit_Base
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, field_num1);
        }
    }
}