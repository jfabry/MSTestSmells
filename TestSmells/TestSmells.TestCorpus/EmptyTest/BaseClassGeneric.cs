using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{

    public class EmptyTest_BaseClassGeneric_Base<T>
    {

        [TestMethod]
        public void InheritedTest()
        {

        }

    }

    [TestClass]
    public class EmptyTest_BaseClassGeneric : EmptyTest_BaseClassGeneric_Base<int>
    {
    }
}