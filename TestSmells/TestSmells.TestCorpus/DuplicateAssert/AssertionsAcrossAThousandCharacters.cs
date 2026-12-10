using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

// Layout matters here: the first assertion of the test starts just before offset 1000 of this file and the second one after it, so that
// the two positions do not have the same number of digits. The filler comment below puts them there; keep that when editing the file.
// ------------------------------------------------------------------------------------------------
// ------------------------------------------------------------------------------------------------
// ------------------------------------------------------------------------------------------------
// --------------------------
namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_AssertionsAcrossAThousandCharacters
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();

            Assert.AreEqual(b, a);
            b.Add(1);
            Assert.AreEqual(b, a);
        }
    }
}
