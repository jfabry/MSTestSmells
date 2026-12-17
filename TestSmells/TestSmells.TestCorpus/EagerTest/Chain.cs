using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_Chain
    {
        // One method is checked, twice: Build() only produces the object that IsValid() is called on.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_Chain_Calc();

            Assert.IsTrue(c.Build().IsValid());
            Assert.IsTrue(c.Build().IsValid());
        }
    }

    public class EagerTest_Chain_Calc
    {
        public EagerTest_Chain_Calc Build() => this;
        public bool IsValid() => true;
    }
}