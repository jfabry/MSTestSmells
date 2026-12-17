using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_InitCallsLocalFunction
    {
        private int field_num1;
        private int field_num2;

        [TestInitialize]
        public void Init()
        {
            void Setup()
            {
                field_num1 = 1;
                field_num2 = 2;
            }

            Setup();
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, field_num1);
        }
    }
}