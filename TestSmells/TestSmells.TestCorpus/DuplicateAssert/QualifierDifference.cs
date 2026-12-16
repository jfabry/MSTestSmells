using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_QualifierDifference
    {
        // The same call, written with and without this. or a namespace: the same method, so a duplicate.
        [TestMethod]
        public void TestMethod1()
        {
            int x = -1;
            Assert.AreEqual(1, Foo());
            Assert.AreEqual(1, this.Foo());
            Assert.AreEqual(1, Math.Abs(x));
            Assert.AreEqual(1, System.Math.Abs(x));
        }

        private int Foo() => 1;
    }
}