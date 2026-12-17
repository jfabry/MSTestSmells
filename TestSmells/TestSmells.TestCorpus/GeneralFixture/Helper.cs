using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_Helper
    {
        private int field_num1;
        private int field_num2;
        private int field_num3;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
            field_num2 = 2;
            field_num3 = 3;
        }

        private int Get() => field_num1;

        private int Twice()
        {
            return Get() * 2;
        }

        private int Prop => field_num2;

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(2, Twice());
            Assert.AreEqual(2, Prop);
        }
    }
}