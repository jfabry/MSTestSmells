using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_StrLStrL
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "foo";
            string b = "bar";

            Assert.AreNotEqual("foo", "bar");
        }
    }
}