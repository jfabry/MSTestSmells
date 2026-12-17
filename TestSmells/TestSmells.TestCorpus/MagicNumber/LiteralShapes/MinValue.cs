using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_MinValue
    {
        [TestMethod]
        public void TestMethod()
        {
            var x = int.MinValue;
            Assert.AreEqual(-2147483648, x);
        }
    }
}