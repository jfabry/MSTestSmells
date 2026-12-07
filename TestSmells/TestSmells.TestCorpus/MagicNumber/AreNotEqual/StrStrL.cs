using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_StrStrL
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "foo";

            Assert.AreNotEqual(a, "bar");
        }
    }
}