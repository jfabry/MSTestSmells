using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_NameofIsNotAUse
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
            Assert.AreEqual("field_num1", nameof(field_num1));
        }
    }
}