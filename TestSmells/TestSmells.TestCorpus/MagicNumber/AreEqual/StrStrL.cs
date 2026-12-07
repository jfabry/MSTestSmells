using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_StrStrL
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "foo";

            Assert.AreEqual(a, "bar");
        }
    }
}