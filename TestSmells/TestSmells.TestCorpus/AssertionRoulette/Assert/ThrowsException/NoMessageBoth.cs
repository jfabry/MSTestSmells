using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System;
namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_ThrowsException_NoMessageBoth
    {
        [TestMethod]
        public void TestMethod()
        {
            var a = new List<int>();
            Assert.ThrowsException<ArgumentNullException>(() => a.Add(1));

            var c = new List<int>();
            Assert.ThrowsException<ArgumentNullException>(() => c.Add(1));
        }
    }
}