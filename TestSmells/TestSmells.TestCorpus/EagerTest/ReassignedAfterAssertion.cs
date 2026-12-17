using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_ReassignedAfterAssertion
    {
        // r is assigned Mul(1, 2) after the last assertion, so only Run is checked.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_ReassignedAfterAssertion_Calc();

            var r = c.Run();
            Assert.AreEqual(1, r);
            Assert.AreEqual(1, r);
            r = c.Mul(1, 2);
        }

        // r is assigned Mul(1, 2) before the second assertion, so Run and Mul are both checked.
        [TestMethod]
        public void TestMethod2()
        {
            var c = new EagerTest_ReassignedAfterAssertion_Calc();

            var r = c.Run();
            Assert.AreEqual(1, r);
            r = c.Mul(1, 2);
            Assert.AreEqual(2, r);
        }
    }

    public class EagerTest_ReassignedAfterAssertion_Calc
    {
        public int Run() => 1;
        public int Mul(int a, int b) => a * b;
    }
}