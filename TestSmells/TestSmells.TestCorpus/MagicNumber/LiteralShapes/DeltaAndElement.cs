using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_DeltaAndElement
    {
        [TestMethod]
        public void TestMethod()
        {
            var x = Environment.ProcessorCount * 1.5;
            var ids = new[] { Environment.ProcessorCount };
            Assert.AreEqual(x, x, 0.5);
            Assert.AreNotEqual(x, x + x, delta: 0.25);
            CollectionAssert.Contains(ids, 42);
            CollectionAssert.DoesNotContain(ids, element: 43);
            CollectionAssert.Contains(ids, Environment.ProcessorCount, "number {0}", 44);
        }
    }
}