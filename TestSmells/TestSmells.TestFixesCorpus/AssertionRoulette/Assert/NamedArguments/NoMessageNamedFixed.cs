using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_NamedArguments_NoMessageNamed
    {
        // The calls use named arguments, so the message is added by name as well.
        [TestMethod]
        public void TestMethod()
        {
            string a = "abab";
            string b = "ab";
            Assert.AreEqual(actual: 1, expected: 1, message: "TODO: message");
            StringAssert.Contains(value: a, substring: b, comparisonType: StringComparison.Ordinal, message: "TODO: message");
            Assert.IsTrue(condition: true, message: "TODO: message");
        }
    }
}