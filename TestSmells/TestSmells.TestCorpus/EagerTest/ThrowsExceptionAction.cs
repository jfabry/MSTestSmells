using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class EagerTest_ThrowsExceptionAction
    {
        // The call under test of ThrowsException is in its action: Parse and Format are two methods checked.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_ThrowsExceptionAction_Calc();

            Assert.ThrowsException<ArgumentException>(() => c.Parse(null));
            Assert.ThrowsException<FormatException>(() => c.Format("x"));
        }

        // Parse twice is one method.
        [TestMethod]
        public void TestMethod2()
        {
            var c = new EagerTest_ThrowsExceptionAction_Calc();

            Assert.ThrowsException<ArgumentException>(() => c.Parse(null));
            Assert.ThrowsException<ArgumentException>(() => c.Parse(""));
        }

        // The action can also be a method group: Boom1 and Boom2 are two methods checked.
        [TestMethod]
        public void TestMethod3()
        {
            var c = new EagerTest_ThrowsExceptionAction_Calc();

            Assert.ThrowsException<ArgumentException>(c.Boom1);
            Assert.ThrowsException<FormatException>(c.Boom2);
        }

        // Checking the exception that ThrowsException returns is checking what Parse threw: one method.
        [TestMethod]
        public void TestMethod4()
        {
            var c = new EagerTest_ThrowsExceptionAction_Calc();

            var error = Assert.ThrowsException<ArgumentException>(() => c.Parse(null));
            Assert.AreEqual("empty", error.Message);
        }
    }

    public class EagerTest_ThrowsExceptionAction_Calc
    {
        public int Parse(string s)
        {
            if (string.IsNullOrEmpty(s)) { throw new ArgumentException("empty"); }
            return 1;
        }
        public int Format(string s) => throw new FormatException(s);
        public void Boom1() => throw new ArgumentException("1");
        public void Boom2() => throw new FormatException("2");
    }
}