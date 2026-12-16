using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_StringAssert_ComparisonType_MessageBeforeComparisonType
    {
        // The message is neither the last parameter nor followed only by "parameters": the StringComparison comes after it.
        [TestMethod]
        public void TestMethod()
        {
            string a = "abab";
            string b = "ab";
            StringAssert.Contains(a, b, "message", StringComparison.Ordinal);
            StringAssert.StartsWith(a, b, "message", StringComparison.Ordinal);
            StringAssert.EndsWith(a, b, "message {0}", StringComparison.Ordinal, 1);
        }
    }
}