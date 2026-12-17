using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EmptyTest_BareReturn
    {
        [TestMethod]
        public void TestMethod1()
        {
            throw new NotImplementedException();
            return;
        }
    }
}