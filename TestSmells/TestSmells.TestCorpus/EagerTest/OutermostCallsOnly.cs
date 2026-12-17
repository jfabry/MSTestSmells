using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_OutermostCallsOnly
    {
        // Two methods are checked, IsValid and Add. Build and Make only prepare what they are called on or with,
        // so they are not among the methods the diagnostic names.
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_OutermostCallsOnly_Calc();

            Assert.IsTrue(c.Build().IsValid());
            Assert.AreEqual(5, c.Add(Make(2), 3));
        }

        private static int Make(int n) => n;
    }

    public class EagerTest_OutermostCallsOnly_Calc
    {
        public EagerTest_OutermostCallsOnly_Calc Build() => this;
        public bool IsValid() => true;
        public int Add(int a, int b) => a + b;
    }
}