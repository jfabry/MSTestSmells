using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public class GeneralFixture_FieldOfAnotherClass_Holder
    {
        public int Value;
    }

    [TestClass]
    public class GeneralFixture_FieldOfAnotherClass
    {
        private int field_num1;

        [TestInitialize]
        public void Init()
        {
            var holder = new GeneralFixture_FieldOfAnotherClass_Holder();
            holder.Value = 1;
            field_num1 = 1;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, field_num1);
        }
    }
}
