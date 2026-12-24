using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class SleepyTest_ClassWithABaseInALibrary : SleepyTest_BaseInALibrary
    {
        [TestMethod]
        public void CallsAHelperOfTheBaseClass()
        {
            Pause();
        }
    }
}