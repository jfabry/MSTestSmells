using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public abstract class UnknownTest_Abstract
    {
        // There is no body to look for assertions in
        [TestMethod]
        public abstract void WithoutABody();

        [TestMethod]
        public virtual void WithABody()
        {
        }
    }
}