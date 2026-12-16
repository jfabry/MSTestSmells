using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_SameNameDifferentLocals
    {
        // Two different locals that happen to have the same name: not the same condition.
        [TestMethod]
        public void TestMethod1()
        {
            {
                var x = 1;
                Assert.IsTrue(x > 0);
            }
            {
                var x = 2;
                Assert.IsTrue(x > 0);
            }
        }
    }
}