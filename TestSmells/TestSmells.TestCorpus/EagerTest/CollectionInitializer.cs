using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_CollectionInitializer
    {
        [TestMethod]
        public void TestMethod1()
        {
            var bag = new EagerTest_CollectionInitializer_Bag { 1, 2 };

            Assert.AreEqual(0, bag.Count());
            Assert.IsNotNull(bag);
        }

    }

    public class EagerTest_CollectionInitializer_Bag : System.Collections.IEnumerable
    {
        public void Add(int item) { }
        public int Count() => 0;
        public System.Collections.IEnumerator GetEnumerator() => null;
    }
}
