using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_TwoCasts
    {
        [TestMethod]
        public void TestMethod()
        {
            long x = 5;
            Assert.AreEqual((long)(int)5, x);
        }
    }
}
