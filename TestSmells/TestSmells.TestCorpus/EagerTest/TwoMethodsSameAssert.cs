using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_TwoMethodsSameAssert
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new EagerTest_TwoMethodsSameAssert_Car();
            var b = new EagerTest_TwoMethodsSameAssert_Car();

            var expected = a.Equals(b);
            var expected2 = a.Contains(1);
            Assert.IsTrue(expected2);
        }
    }
    public class EagerTest_TwoMethodsSameAssert_Car
    {
        public EagerTest_TwoMethodsSameAssert_Car() { }
        public bool Contains(int a)
        {
            return a == 1;
        }
        public bool Equals(EagerTest_TwoMethodsSameAssert_Car other)
        {
            return other == this;
        }
    }
}