using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_ChainThroughLocal
    {
        // One method is checked, IsValid, twice: Build() made the object that IsValid() is called on.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_ChainThroughLocal_Calc();
            var o = c.Build();

            Assert.IsTrue(o.IsValid());
            Assert.IsTrue(o.IsValid());
        }

        // A property of what Run() returned is checked, so Run is a method under test, besides Check.
        [TestMethod]
        public void TestMethod2()
        {
            var c = new EagerTest_ChainThroughLocal_Calc();
            var r = c.Run();

            Assert.AreEqual(1, r.Size);
            Assert.IsTrue(c.Check());
        }
    }

    public class EagerTest_ChainThroughLocal_Calc
    {
        public EagerTest_ChainThroughLocal_Calc Build() => this;
        public bool IsValid() => true;
        public EagerTest_ChainThroughLocal_Calc Run() => this;
        public int Size => 1;
        public bool Check() => true;
    }
}