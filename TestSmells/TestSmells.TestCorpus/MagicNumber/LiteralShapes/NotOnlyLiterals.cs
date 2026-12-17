using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_NotOnlyLiterals
    {
        private const int Ten = 10;

        [TestMethod]
        public void TestMethod()
        {
            var x = 10;
            var four = 4;
            Assert.AreEqual(Ten, x);
            Assert.AreEqual(Ten * 2, x * 2);
            Assert.AreEqual(1 + Ten - 1, x);
            Assert.AreEqual(x + 0, x);
            Assert.AreEqual(sizeof(int), four);
            Assert.AreEqual(int.MaxValue, int.MaxValue);
        }
    }
}