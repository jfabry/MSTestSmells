using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class EmptyTest_TestNotEmptyExpressionBody
    {
        [TestMethod]
        public void TestMethod1() => Console.WriteLine("not empty");
    }
}