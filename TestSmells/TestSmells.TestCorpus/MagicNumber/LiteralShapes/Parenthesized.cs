using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_Parenthesized
    {
        [TestMethod]
        public void TestMethod()
        {
            var x = 5;
            Assert.AreEqual((5), x);
        }
    }
}
