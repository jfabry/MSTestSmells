using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_SubsetAssertions
    {
        private readonly List<int> wanted = new List<int> { 1 };
        private readonly List<int> none = new List<int>();

        [TestMethod]
        public void TwoSubsetAssertions()
        {
            var c = new EagerTest_SubsetAssertions_Catalog();

            CollectionAssert.IsSubsetOf(wanted, c.Search());
            CollectionAssert.IsSubsetOf(wanted, c.Recent());
        }

        // The result can be the subset too, and IsNotSubsetOf counts like IsSubsetOf.
        [TestMethod]
        public void SubsetAndOtherAssertion()
        {
            var c = new EagerTest_SubsetAssertions_Catalog();

            CollectionAssert.IsNotSubsetOf(c.Search(), none);
            Assert.AreEqual(1, c.Count());
        }

        // One assertion that counts, even with a method on each side.
        [TestMethod]
        public void OneSubsetAssertion()
        {
            var c = new EagerTest_SubsetAssertions_Catalog();

            CollectionAssert.IsSubsetOf(c.Search(), c.Recent());
        }

        // Either side can be the result, so both are looked at; the helper of the test class that builds one of them does not count.
        [TestMethod]
        public void HelperOnTheOtherSide()
        {
            var c = new EagerTest_SubsetAssertions_Catalog();

            CollectionAssert.IsSubsetOf(c.Search(), Allowed());
            Assert.IsNotNull(c.Search());
        }

        private static List<int> Allowed() => new List<int> { 1, 2 };
    }

    public class EagerTest_SubsetAssertions_Catalog
    {
        public List<int> Search() => new List<int> { 1 };
        public List<int> Recent() => new List<int> { 1 };
        public int Count() => 1;
    }
}