using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_Negative
    {
        [TestMethod]
        public void TestMethod()
        {
            var x = -1;
            Assert.AreEqual(-1, x);
        }
    }
}
