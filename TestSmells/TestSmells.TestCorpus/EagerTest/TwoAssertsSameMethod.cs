using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_TwoAssertsSameMethod
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new EagerTest_TwoAssertsSameMethod_Car();
            var b = new EagerTest_TwoAssertsSameMethod_Car();

            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(b.Equals(a));
        }
    }
    public class EagerTest_TwoAssertsSameMethod_Car
    {
        public EagerTest_TwoAssertsSameMethod_Car() { }
        public bool Contains(int a)
        {
            return a == 1;
        }
        public bool Equals(EagerTest_TwoAssertsSameMethod_Car other)
        {
            return other == this;
        }
    }
}