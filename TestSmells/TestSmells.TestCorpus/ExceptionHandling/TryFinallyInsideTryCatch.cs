using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ExceptionHandling_TryFinallyInsideTryCatch
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int>();
            try
            {
                try
                {
                    a.Add(1);
                }
                finally
                {
                    a.Clear();
                }
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.ToString());
            }
        }
    }
}