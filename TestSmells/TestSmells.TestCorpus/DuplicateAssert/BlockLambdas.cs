using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_BlockLambdas
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.ThrowsException<InvalidOperationException>(() => { A(); });
            Assert.ThrowsException<InvalidOperationException>(() => { B(); });
        }

        private static void A() { throw new InvalidOperationException(); }
        private static void B() { throw new InvalidOperationException(); }
    }
}
