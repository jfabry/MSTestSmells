using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [Ignore]
    public abstract class IgnoredTest_IgnoredBaseClass_Base
    {
        [TestMethod]
        public void BaseTest()
        {
            Assert.AreEqual(1, 1);
        }
    }

    [TestClass]
    public class IgnoredTest_IgnoredBaseClass : IgnoredTest_IgnoredBaseClass_Base
    {
        [TestMethod]
        public void OwnTest()
        {
            Assert.AreEqual(2, 2);
        }
    }
}