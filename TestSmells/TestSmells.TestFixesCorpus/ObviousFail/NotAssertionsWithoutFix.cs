using static Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert;
using CollectionAlias = Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NotAssertionsWithoutFix
    {
        private class Assert { }

        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            IsNotSubsetOf(a, a);
            CollectionAlias.AreNotEqual(a, a);
            CollectionAssert.AreNotEquivalent(a, a);
        }
    }
}