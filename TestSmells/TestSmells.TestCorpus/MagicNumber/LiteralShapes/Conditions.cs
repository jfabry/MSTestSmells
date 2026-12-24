using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_Conditions
    {
        [TestMethod]
        public void ComparedNumbers()
        {
            var a = Environment.ProcessorCount;
            var b = a;
            Assert.IsTrue(a == 1);
            Assert.IsFalse(2 != a);
            Assert.IsTrue(a > 3 && !(a <= 4));
            Assert.IsTrue(a >= -5 | a < 6 * 2);
            Assert.IsTrue(a is 7 or > 8 and not 9);
            Assert.IsTrue(b == a ? a == 10 : a.Equals(11));
            Assert.IsTrue(Equals(a, 12));
            Assert.IsTrue(new List<int> { a }.Contains(13));
        }

        [TestMethod]
        public void NumbersThatAreNotCompared()
        {
            var numbers = new[] { Environment.ProcessorCount };
            var n = numbers.Length;
            Assert.IsTrue(numbers[1] == n);
            Assert.IsTrue(Math.Abs(n - 2) == n + 3);
            Assert.IsTrue(Math.Max(4, n) == n);
            Assert.IsTrue((n & 5) == n);
            Assert.IsTrue(n > Math.Abs(6), "at least {0}", 7);
        }
    }
}