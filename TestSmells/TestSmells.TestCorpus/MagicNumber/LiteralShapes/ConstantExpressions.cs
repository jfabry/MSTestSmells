using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_ConstantExpressions
    {
        [TestMethod]
        public void TestMethod()
        {
            var ten = 10;
            var minusSix = -6;
            var minusFive = -5;
            var eight = 8;
            Assert.AreEqual(5 * 2, ten);
            Assert.AreEqual(~5, minusSix);
            Assert.AreEqual(-(2 + 3), minusFive);
            Assert.AreEqual(checked(5 * 2), ten);
            Assert.AreEqual(eight, 1 << 3);
        }
    }
}