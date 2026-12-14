using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{

    public class EmptyTest_BaseClassConcrete_Base
    {

        [TestMethod]
        public void InheritedTest()
        {

        }

    }

    [TestClass]
    public class EmptyTest_BaseClassConcrete : EmptyTest_BaseClassConcrete_Base
    {
    }
}