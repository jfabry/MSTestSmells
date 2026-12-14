using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{

    public abstract class EmptyTest_BaseClassAbstract_Base
    {

        [TestMethod]
        public void InheritedTest()
        {

        }

        // Empty as well, but not a test method
        public void Helper()
        {

        }

    }

    [TestClass]
    public class EmptyTest_BaseClassAbstract : EmptyTest_BaseClassAbstract_Base
    {
    }
}