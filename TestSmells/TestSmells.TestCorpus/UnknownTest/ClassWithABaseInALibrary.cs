using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_ClassWithABaseInALibrary : UnknownTest_BaseInALibrary
    {
        [TestMethod]
        public void CallsAHelperOfTheBaseClass()
        {
            Check();
        }
    }
}