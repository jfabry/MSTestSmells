using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [Ignore]
    public abstract class GeneralFixture_IgnoredBaseClass_Base
    {
        protected int field_num1;

        [TestInitialize]
        public void Init()
        {
            field_num1 = 1;
        }
    }

    [TestClass]
    public class GeneralFixture_IgnoredBaseClass : GeneralFixture_IgnoredBaseClass_Base
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(true);
        }
    }
}