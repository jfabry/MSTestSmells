using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_EmptyMessage_EmptyMessages
    {
        private const string NoText = "";

        // A message that is empty, null or only white space explains nothing, so it counts as missing.
        [TestMethod]
        public void TestMethod()
        {
            bool b = true;
            Assert.IsTrue(b, "");
            Assert.IsTrue(b, null);
            Assert.IsTrue(b, string.Empty);
            Assert.IsTrue(b, "  ");
            Assert.IsTrue(b, NoText);
            Assert.IsTrue(b, "", 1);
            Assert.IsTrue(condition: b, message: "");
        }
    }
}