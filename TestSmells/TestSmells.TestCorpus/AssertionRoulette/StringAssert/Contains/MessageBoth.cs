using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_Contains_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "abc";
            string b = "ab";
            StringAssert.Contains(a, b, "Expected a, actual b");

            string c = "cde";
            string d = "de";
            StringAssert.Contains(c, d, "Expected c, actual d");
        }
    }
}