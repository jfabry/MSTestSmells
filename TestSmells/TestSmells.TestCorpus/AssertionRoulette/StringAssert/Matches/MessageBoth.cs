using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.RegularExpressions;
namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_Matches_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            Regex rx = new Regex(@"\b(?<word>\w+)\s+(\k<word>)\b",
          RegexOptions.Compiled | RegexOptions.IgnoreCase);

            string a = "abc";
            StringAssert.Matches(a, rx, "Expected a, actual b");

            string c = "cde";
            StringAssert.Matches(c, rx, "Expected c, actual d");
        }
    }
}