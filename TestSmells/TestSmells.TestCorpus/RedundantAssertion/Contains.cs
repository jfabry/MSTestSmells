using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_Contains
    {
        [TestMethod]
        public void TestMethod1()
        {
            string a = "hello";
            StringAssert.Contains(a, a);
        }
    }
}