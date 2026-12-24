using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_Zero
    {
        [TestMethod]
        public void TestMethod()
        {
            var a = Environment.ProcessorCount;
            var x = a * 1.5;
            var ids = new[] { a };
            Assert.AreEqual(0, a);
            Assert.AreNotEqual(-0, a);
            Assert.AreEqual(0.0, x, 0.0);
            Assert.AreEqual(0m, (decimal)a);
            Assert.AreEqual((long)0, a);
            Assert.AreEqual(5 - 5, a);
            CollectionAssert.DoesNotContain(ids, 0);
            Assert.IsTrue(a > 0 && a is not 0);
        }
    }
}