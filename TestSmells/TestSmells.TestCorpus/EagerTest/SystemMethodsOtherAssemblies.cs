using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace Corpus
{
    [TestClass]
    public class EagerTest_SystemMethodsOtherAssemblies
    {
        [TestMethod]
        public void TestMethod1()
        {
            var list = new List<int>();

            Assert.IsFalse(list.Contains(1));
            Assert.IsFalse(list.Any());
        }
    }
}
