using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_SimpleEagerTestSystem
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();

            Assert.IsTrue(a.Contains(1));
            Assert.IsTrue(a.Equals(b));
        }
    }

}