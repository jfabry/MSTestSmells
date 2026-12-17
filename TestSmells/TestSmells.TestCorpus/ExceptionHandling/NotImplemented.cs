using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class ExceptionHandling_NotImplemented
    {
        // What the code fix of EmptyTest writes.
        [TestMethod]
        public void TestMethod1()
        {
            throw new NotImplementedException();
        }

        [TestMethod]
        public void TestMethod2()
        {
            throw new NotImplementedException("not written yet");
        }
    }
}