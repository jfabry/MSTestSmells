using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_EmptyMessage_RealMessages
    {
        // None of these is a constant empty message: a text, a format string with arguments, an interpolated string, and
        // values that are only known at run time.
        [TestMethod]
        public void TestMethod()
        {
            bool b = true;
            string reason = "";
            Assert.IsTrue(b, "b is true");
            Assert.IsTrue(b, "{0}", 1);
            Assert.IsTrue(b, $"b is {b}");
            Assert.IsTrue(b, reason);
            Assert.IsTrue(condition: b, message: "named");
        }
    }
}