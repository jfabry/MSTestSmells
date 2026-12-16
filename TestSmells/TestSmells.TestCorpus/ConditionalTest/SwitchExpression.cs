using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class ConditionalTest_SwitchExpression
    {
        [TestMethod]
        public void TestMethod1()
        {
            int x = 1;
            var y = x switch
            {
                1 => "a",
                _ => "b"
            };
            Assert.AreEqual("a", y);
        }
    }
}