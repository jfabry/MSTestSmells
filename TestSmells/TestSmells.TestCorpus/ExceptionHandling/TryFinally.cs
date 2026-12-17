using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ExceptionHandling_TryFinally
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            try
            {
                a.Add(1);
            }
            finally
            {
                a.Clear();
            }
            Assert.AreEqual(0, a.Count);
        }
    }
}