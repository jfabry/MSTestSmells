using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreNotEqual_StrLStr
    {
        [TestMethod]
        public void TestMethod()
        {
            string b = "bar";

            Assert.AreNotEqual("foo", b);
        }
    }
}