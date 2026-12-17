using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EagerTest_CallInArgument
    {
        // One method is checked, twice: Make() only prepares an argument of Add().
        [TestMethod]
        public void TestMethod1()
        {
            var c = new EagerTest_CallInArgument_Calc();

            Assert.AreEqual(5, c.Add(Make(2), 3));
            Assert.AreEqual(7, c.Add(Make(4), 3));
        }

        private static int Make(int n) => n;
    }

    public class EagerTest_CallInArgument_Calc
    {
        public int Add(int a, int b) => a + b;
    }
}