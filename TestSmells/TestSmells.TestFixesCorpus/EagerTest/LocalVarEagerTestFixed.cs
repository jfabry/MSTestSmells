using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_LocalVarEagerTest
    {
        [TestMethod]
        public void TestMethod1_1()
        {
            var a = new EagerTest_LocalVarEagerTest_Car();
            var b = new EagerTest_LocalVarEagerTest_Car();

            var ex1 = a.Contains(1);
            var ex2 = a.Equals(b);

            Assert.IsTrue(ex1);

        }

        [TestMethod]
        public void TestMethod1_2()
        {
            var a = new EagerTest_LocalVarEagerTest_Car();
            var b = new EagerTest_LocalVarEagerTest_Car();

            var ex1 = a.Contains(1);
            var ex2 = a.Equals(b);


            Assert.IsTrue(ex2);
        }
    }
    public class EagerTest_LocalVarEagerTest_Car
    {
        public EagerTest_LocalVarEagerTest_Car() { }
        public bool Contains(int a)
        {
            return a == 1;
        }
        public bool Equals(EagerTest_LocalVarEagerTest_Car other)
        {
            return other == this;
        }
    }
}