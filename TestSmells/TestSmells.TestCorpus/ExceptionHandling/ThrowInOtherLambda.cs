using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class ExceptionHandling_ThrowInOtherLambda
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new List<int> { 1 };
            a.ForEach(x => throw new Exception("smelly exception"));
        }
    }
}