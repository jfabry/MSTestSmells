using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    // An attribute that derives from ExpectedExceptionBaseAttribute checks the exception too
    public class UnknownTest_ExpectedException_Mine : ExpectedExceptionBaseAttribute
    {
        protected override void Verify(Exception exception)
        {
        }
    }

    [TestClass]
    public class UnknownTest_ExpectedException
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ThrowsAsExpected()
        {
            throw new ArgumentException();
        }

        [TestMethod]
        [UnknownTest_ExpectedException_Mine]
        public void ThrowsThroughASubclass()
        {
            throw new InvalidOperationException();
        }

        [TestMethod]
        [Description("Not an expected exception")]
        public void OtherAttribute()
        {
            var x = 1;
        }

        [TestMethod]
        public void NoAttribute()
        {
            var x = 1;
        }
    }
}