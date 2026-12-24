using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class IgnoredTest_ClassWithABaseInALibrary : IgnoredTest_BaseInALibrary
    {
        [Ignore]
        [TestMethod]
        public void IgnoredHere()
        {
        }

        [TestMethod]
        public void IgnoredByTheBaseClass()
        {
        }
    }
}