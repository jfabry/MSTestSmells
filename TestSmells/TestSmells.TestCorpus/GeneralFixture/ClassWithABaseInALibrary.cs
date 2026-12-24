using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_ClassWithABaseInALibrary : GeneralFixture_BaseInALibrary
    {
        private int unused;

        [TestInitialize]
        public void SetUp()
        {
            Prepare();
            unused = 2;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(true);
        }
    }
}