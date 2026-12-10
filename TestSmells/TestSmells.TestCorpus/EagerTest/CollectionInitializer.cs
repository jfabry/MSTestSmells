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

            Assert.AreEqual(0, Count(bag));
            Assert.IsNotNull(bag);
        }

        private static int Count(EagerTest_CollectionInitializer_Bag bag) => 0;
    }

    public class EagerTest_CollectionInitializer_Bag : System.Collections.IEnumerable
    {
        public void Add(int item) { }
        public System.Collections.IEnumerator GetEnumerator() => null;
    }
}
