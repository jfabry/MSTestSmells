using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EmptyTest_EmptyTestWithComments
    {
        [TestMethod]
        public void TestMethod1()
        {
            //Comment
            throw new NotImplementedException();
        }
    }
}