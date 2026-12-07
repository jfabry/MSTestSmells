using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_LongLongL
    {
        [TestMethod]
        public void TestMethod()
        {
            long a = 1;
            Assert.AreEqual(a, 2l);
        }
    }
}