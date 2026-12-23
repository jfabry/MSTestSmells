using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_SubsetAssertionsSplit
    {
        [TestMethod]
        public void TestMethod1_1()
        {
            var c = new EagerTest_SubsetAssertionsSplit_Catalog();
            var wanted = new List<int> { 1 };

            CollectionAssert.IsSubsetOf(wanted, c.Search());
            c.Recent();
        }

        [TestMethod]
        public void TestMethod1_2()
        {
            var c = new EagerTest_SubsetAssertionsSplit_Catalog();
            var wanted = new List<int> { 1 };

            c.Search();
            CollectionAssert.IsSubsetOf(wanted, c.Recent());
        }
    }

    public class EagerTest_SubsetAssertionsSplit_Catalog
    {
        public List<int> Search() => new List<int> { 1 };
        public List<int> Recent() => new List<int> { 1 };
    }
}