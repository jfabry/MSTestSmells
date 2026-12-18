using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_LeadingComment
    {
        [TestMethod]
        public void TestMethod1()
        {
            // This step is not written yet.
            Assert.Fail(); // for now
        }
    }
}