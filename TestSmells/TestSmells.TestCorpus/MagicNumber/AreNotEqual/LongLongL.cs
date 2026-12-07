using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_LongLongL
    {
        [TestMethod]
        public void TestMethod()
        {
            long a = 1;
            Assert.AreNotEqual(a, 2l);
        }
    }
}