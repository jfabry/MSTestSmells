using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_GenericInstantiations
    {
        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(0, EagerTest_GenericInstantiations_Source.Get<int>());
            Assert.AreEqual("", EagerTest_GenericInstantiations_Source.Get<string>());
        }
    }

    public static class EagerTest_GenericInstantiations_Source
    {
        public static TValue Get<TValue>() => default;
    }
}
