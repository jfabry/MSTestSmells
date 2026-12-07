using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.RegularExpressions;
namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_DoesNotMatch_MessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            Regex rx = new Regex(@"\b(?<word>\w+)\s+(\k<word>)\b",
          RegexOptions.Compiled | RegexOptions.IgnoreCase);

            string a = "abc";
            StringAssert.DoesNotMatch(a, rx, "Expected a, actual b");

            string c = "cde";
            StringAssert.DoesNotMatch(c, rx, "Expected c, actual d");
        }
    }
}