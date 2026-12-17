using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EmptyTest_BodiesThatDoSomething
    {
        // An empty statement next to a call.
        [TestMethod]
        public void TestMethod1()
        {
            ;
            System.Console.WriteLine("x");
        }

        // A bare block that contains a call.
        [TestMethod]
        public void TestMethod2()
        {
            {
                System.Console.WriteLine("x");
            }
        }

        // The initializer is a call, not a constant.
        [TestMethod]
        public void TestMethod3()
        {
            int x = Compute();
        }

        // A call, then a bare return.
        [TestMethod]
        public void TestMethod4()
        {
            System.Console.WriteLine("x");
            return;
        }

        private static int Compute() => 1;
    }
}