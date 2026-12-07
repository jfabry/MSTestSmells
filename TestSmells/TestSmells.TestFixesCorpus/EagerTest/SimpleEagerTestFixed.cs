using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_SimpleEagerTest
    {
        [TestMethod]
        public void TestMethod1_1()
        {
            var a = new EagerTest_SimpleEagerTest_Car();
            var b = new EagerTest_SimpleEagerTest_Car();

            Assert.IsTrue(a.Contains(1));
            a.Equals(b);
        }

        [TestMethod]
        public void TestMethod1_2()
        {
            var a = new EagerTest_SimpleEagerTest_Car();
            var b = new EagerTest_SimpleEagerTest_Car();

            a.Contains(1);
            Assert.IsTrue(a.Equals(b));
        }
    }
    public class EagerTest_SimpleEagerTest_Car
    {
        public EagerTest_SimpleEagerTest_Car() { }
        public bool Contains(int a)
        {
            return a == 1;
        }
        public bool Equals(EagerTest_SimpleEagerTest_Car other)
        {
            return other == this;
        }
    }
}