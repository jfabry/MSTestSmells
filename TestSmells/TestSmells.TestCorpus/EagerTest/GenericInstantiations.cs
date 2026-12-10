using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_GenericInstantiations
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(0, Get<int>());
            Assert.AreEqual("", Get<string>());
        }

        private static TValue Get<TValue>() => default;
    }
}
