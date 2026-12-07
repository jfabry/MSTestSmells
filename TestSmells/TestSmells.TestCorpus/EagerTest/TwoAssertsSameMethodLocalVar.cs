using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_TwoAssertsSameMethodLocalVar
    {
        [TestMethod]
        public void TestMethod1()
        {
            var a = new EagerTest_TwoAssertsSameMethodLocalVar_Car();
            var b = new EagerTest_TwoAssertsSameMethodLocalVar_Car();

            var ex1 = a.Equals(b);
            var ex2 = b.Equals(a);
            
            Assert.IsTrue(ex1);
            Assert.IsTrue(ex2);
        }
    }
    public class EagerTest_TwoAssertsSameMethodLocalVar_Car
    {
        public EagerTest_TwoAssertsSameMethodLocalVar_Car() { }
        public bool Contains(int a)
        {
            return a == 1;
        }
        public bool Equals(EagerTest_TwoAssertsSameMethodLocalVar_Car other)
        {
            return other == this;
        }
    }
}