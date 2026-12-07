using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class IgnoredTest_IgnoredTestInListMiddle
    {

        [TestMethod, Ignore, Description("Hello")]
        public void TestMethod1()
        {
            var a = new List<int>();
            var b = new List<int>();

            Assert.AreEqual(b, a);
        }
    }
}