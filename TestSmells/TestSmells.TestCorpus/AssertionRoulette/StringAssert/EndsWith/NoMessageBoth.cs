using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_EndsWith_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "abc";
            string b = "ab";
            StringAssert.EndsWith(a, b);

            string c = "cde";
            string d = "de";
            StringAssert.EndsWith(c, d);
        }
    }
}