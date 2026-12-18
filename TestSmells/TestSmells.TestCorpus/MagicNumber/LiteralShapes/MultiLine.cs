using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_MultiLine
    {
        [TestMethod]
        public void TestMethod()
        {
            var ten = 10;
            Assert.AreEqual(5 *
                2, ten);
        }
    }
}