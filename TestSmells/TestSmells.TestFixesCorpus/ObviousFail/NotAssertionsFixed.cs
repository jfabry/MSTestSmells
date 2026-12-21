using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_NotAssertions
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            var o = new object();
            Assert.Fail();
            Assert.Fail("with a message");
            Assert.Fail("{0} and a delta", 1);
            Assert.Fail(message: "named");
            Assert.Fail();
            Assert.Fail();
            Assert.Fail("collection");
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Fail();
            Assert.Fail("boxed");
        }
    }
}