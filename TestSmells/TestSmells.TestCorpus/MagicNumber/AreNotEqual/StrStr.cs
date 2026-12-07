using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_StrStr
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "foo";
            string b = "bar";

            Assert.AreNotEqual(a, b);
        }
    }
}