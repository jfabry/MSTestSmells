using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_BlockLambdas
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(Run(() => { A(); }), Run(() => { B(); }));
        }

        private static void A() { }
        private static void B() { }
        private static int Run(Action action) { action(); return 0; }
    }
}
