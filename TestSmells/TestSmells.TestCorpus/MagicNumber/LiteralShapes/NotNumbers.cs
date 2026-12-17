using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_NotNumbers
    {
        [TestMethod]
        public void TestMethod()
        {
            var text = "ab";
            var yes = true;
            var ninetyEight = 98;
            Assert.AreEqual("a" + "b", text);
            Assert.AreEqual(1 < 2, yes);
            Assert.AreEqual('a' + 1, ninetyEight);
        }
    }
}