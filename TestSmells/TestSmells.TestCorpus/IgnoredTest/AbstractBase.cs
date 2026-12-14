using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public abstract class IgnoredTest_AbstractBase_Base
    {

        [Ignore, TestMethod]
        public void TestMethod1()
        {
        }
    }

    [TestClass]
    public class IgnoredTest_AbstractBase : IgnoredTest_AbstractBase_Base
    {
    }
}