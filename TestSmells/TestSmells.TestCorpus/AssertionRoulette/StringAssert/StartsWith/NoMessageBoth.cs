using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_StartsWith_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            string a = "abc";
            string b = "ab";
            StringAssert.StartsWith(a, b);

            string c = "cde";
            string d = "de";
            StringAssert.StartsWith(c, d);
        }
    }
}