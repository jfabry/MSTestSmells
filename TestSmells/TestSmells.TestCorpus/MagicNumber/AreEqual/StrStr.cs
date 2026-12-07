using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_StrStr
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "foo";
            string b = "bar";

            Assert.AreEqual(a, b);
        }
    }
}