using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public abstract class GeneralFixture_InheritedHelper_Base
    {
        protected int field_num1;
        protected int field_num2;

        protected int Get() => field_num1;
    }

    [TestClass]
    public class GeneralFixture_InheritedHelper : GeneralFixture_InheritedHelper_Base
    {
        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
            field_num2 = 2;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, Get());
        }
    }
}