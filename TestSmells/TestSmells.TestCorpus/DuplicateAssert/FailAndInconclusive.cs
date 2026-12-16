using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_FailAndInconclusive
    {
        // Fail and Inconclusive are unconditional: they check nothing, so two of them are not a duplicated condition.
        // Only the two IsTrue are duplicates.
        [TestMethod]
        public void TestMethod1()
        {
            int x = 1;
            try { Check(1); Assert.Fail(); } catch (ArgumentException) { }
            try { Check(2); Assert.Fail(); } catch (InvalidOperationException) { }
            if (x == 2) { Assert.Inconclusive("not now"); }
            if (x == 3) { Assert.Inconclusive("not now"); }
            Assert.IsTrue(x == 1);
            Assert.IsTrue(x == 1);
        }

        private static void Check(int n)
        {
            if (n == 1) { throw new ArgumentException(); }
            throw new InvalidOperationException();
        }
    }
}