using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading;

namespace Corpus
{
    [TestClass]
    public class ExceptionHandling_CleanTest
    {

        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();
            Assert.AreEqual(b, a);

        }
    }
}