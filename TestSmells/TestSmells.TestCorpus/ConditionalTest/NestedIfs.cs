using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_NestedIfs
    {
        // An if inside the block of another one is not a chain: both are reported
        [TestMethod]
        public void TestMethod1()
        {
            int x = 2;
            if (x > 0)
            {
                if (x > 1)
                {
                    Assert.AreEqual(2, x);
                }
            }
        }
    }
}