using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_NamedArguments
    {
        [TestMethod]
        public void TestMethod()
        {
            var x = 5;
            Assert.AreEqual(expected: 5, actual: x);
            Assert.AreEqual(actual: x, expected: 5);
        }
    }
}