using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public abstract class GeneralFixture_InheritedGeneric_Base<T>
    {
        protected int field_num1;
        protected int field_num2;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
            field_num2 = 2;
        }

        protected int Get() => field_num1;
    }

    [TestClass]
    public class GeneralFixture_InheritedGeneric : GeneralFixture_InheritedGeneric_Base<string>
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, Get());
        }
    }
}