using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_IsSubsetOf
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            CollectionAssert.IsSubsetOf(a, a);
        }
    }
}