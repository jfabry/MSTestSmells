using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_AreEqual_StrLStr
    {
        [TestMethod]
        public void TestMethod()
        {
            string b = "bar";

            Assert.AreEqual("foo", b);
        }
    }
}