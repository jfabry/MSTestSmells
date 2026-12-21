using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_SystemAssertMethods
    {
        // Debug.Assert is not run in a release build, and Trace.Assert is no test assertion: neither counts
        [TestMethod]
        public void DebugAssert()
        {
            Debug.Assert(1 + 1 == 2);
        }

        [TestMethod]
        public void TraceAssert()
        {
            Trace.Assert(1 + 1 == 2);
        }
    }
}