using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_NuintLNuint
    {
        [TestMethod]
        public void TestMethod()
        {
            nuint b = 1;
            Assert.AreNotEqual((nuint)1, b);
        }
    }
}