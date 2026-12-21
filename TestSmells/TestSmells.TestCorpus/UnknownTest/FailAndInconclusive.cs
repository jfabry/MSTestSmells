using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_FailAndInconclusive
    {
        // A placeholder test that says so is not an unknown test: Fail and Inconclusive count as assertions, each on its own
        [TestMethod]
        public void OnlyFail()
        {
            Assert.Fail("Not written yet");
        }

        [TestMethod]
        public void OnlyInconclusive()
        {
            Assert.Inconclusive("Not written yet");
        }
    }
}