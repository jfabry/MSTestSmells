using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_ElseIfChain
    {
        // The "else if" branches belong to the first if: one conditional, not one per branch
        [TestMethod]
        public void TestMethod1()
        {
            int x = 2;
            if (x == 1)
            {
                Assert.AreEqual(1, x);
            }
            else if (x == 2)
            {
                Assert.AreEqual(2, x);
            }
            else if (x == 3)
            {
                Assert.AreEqual(3, x);
            }
            else
            {
                Assert.Fail();
            }
        }
    }
}