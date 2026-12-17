using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_OverloadsOfOneMethod
    {
        // Two overloads of Add are one method under test.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_OverloadsOfOneMethod_Calc();

            Assert.AreEqual(3, c.Add(1, 2));
            Assert.AreEqual(3.0, c.Add(1.0, 2.0));
        }

        // Add and Mul: the diagnostic names Add once.
        [TestMethod]
        public void TestMethod2()
        {
            var c = new EagerTest_OverloadsOfOneMethod_Calc();

            Assert.AreEqual(3, c.Add(1, 2));
            Assert.AreEqual(3.0, c.Add(1.0, 2.0));
            Assert.AreEqual(2, c.Mul(1, 2));
        }
    }

    public class EagerTest_OverloadsOfOneMethod_Calc
    {
        public int Add(int a, int b) => a + b;
        public double Add(double a, double b) => a + b;
        public int Mul(int a, int b) => a * b;
    }
}