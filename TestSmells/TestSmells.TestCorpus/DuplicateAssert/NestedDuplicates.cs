using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_NestedDuplicates
    {
        // The two ThrowsException are duplicates, and so are the two IsTrue inside them: only the outer pair is reported.
        [TestMethod]
        public void TestMethod1()
        {
            Assert.ThrowsException<ArgumentException>(() => { Assert.IsTrue(true); Throw(); });
            Assert.ThrowsException<ArgumentException>(() => { Assert.IsTrue(true); Throw(); });
        }

        private static void Throw() { throw new ArgumentException(); }
    }
}