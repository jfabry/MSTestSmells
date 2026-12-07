using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_TestWithHelperAssertion
    {

        private void HelperAssert(object a,  object b)
        {
            return;
        }



        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();

            HelperAssert(b, a);

        }
    }
}