using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_ComparisonType_NoMessageWithComparisonType
    {
        // The overloads with only a StringComparison have no message: it goes before the StringComparison, not at the end.
        [TestMethod]
        public void TestMethod()
        {
            string a = "abab";
            string b = "ab";
            StringAssert.Contains(a, b, "TODO: message", StringComparison.Ordinal);
            StringAssert.StartsWith(a, b, "TODO: message", StringComparison.Ordinal);
            StringAssert.EndsWith(a, b, "TODO: message", StringComparison.Ordinal);
        }
    }
}