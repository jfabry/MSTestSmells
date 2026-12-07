using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_NuintNuintL
    {
        [TestMethod]
        public void TestMethod()
        {
            nuint a = 1;
            Assert.AreNotEqual(a, (nuint)2);
        }
    }
}