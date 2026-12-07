using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_NuintNuint
    {
        [TestMethod]
        public void TestMethod()
        {
            nuint a = 1;
            nuint b = 2;
            Assert.AreEqual(a, b);
        }
    }
}