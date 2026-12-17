using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public abstract class IgnoredTest_IgnoredDerivedClass_Base
    {
        [TestMethod]
        public void BaseTest()
        {
            Assert.AreEqual(1, 1);
        }
    }

    [TestClass, Ignore]
    public class IgnoredTest_IgnoredDerivedClass : IgnoredTest_IgnoredDerivedClass_Base
    {
        [TestMethod]
        public void OwnTest()
        {
            Assert.AreEqual(2, 2);
        }
    }
}