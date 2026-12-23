using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    // A base class of test classes: its methods are helpers of the tests too.
    public class EagerTest_TestClassHelpers_Base
    {
        protected static int ReadCount(EagerTest_TestClassHelpers_Order order) => order.Count;
    }

    [TestClass]
    public class EagerTest_TestClassHelpers : EagerTest_TestClassHelpers_Base
    {
        // Both helpers are looked through to the one method under test, PlaceOrder.
        [TestMethod]
        public void HelpersOnTheCheckedSide()
        {
            var shop = new EagerTest_TestClassHelpers_Shop();
            var order = shop.PlaceOrder("apple");

            Assert.AreEqual("apple", ReadName(order));
            Assert.AreEqual(1, ReadCount(order));
        }

        // Two methods under test, Add and Subtract, not Round twice.
        [TestMethod]
        public void HelperAroundTheMethodsUnderTest()
        {
            var shop = new EagerTest_TestClassHelpers_Shop();

            Assert.AreEqual(3, Round(shop.Add(1, 2)));
            Assert.AreEqual(1, Round(shop.Subtract(3, 2)));
        }

        // A local function is a helper too.
        [TestMethod]
        public void LocalFunctionIsAHelper()
        {
            var shop = new EagerTest_TestClassHelpers_Shop();
            int Twice(int value) => value * 2;

            Assert.AreEqual(6, Twice(shop.Add(1, 2)));
            Assert.AreEqual(3, shop.Add(1, 2));
        }

        // So is a helper that is passed as a method group.
        [TestMethod]
        public void HelperAsAction()
        {
            var shop = new EagerTest_TestClassHelpers_Shop();

            Assert.ThrowsException<System.InvalidOperationException>(Reject);
            Assert.AreEqual(3, shop.Add(1, 2));
        }

        // What a helper calls in its body is not seen.
        [TestMethod]
        public void HelpersThatMakeTheCalls()
        {
            Assert.AreEqual(3, AddOneAndTwo());
            Assert.AreEqual(1, SubtractTwoFromThree());
        }

        private static string ReadName(EagerTest_TestClassHelpers_Order order) => order.Name;
        private static int Round(int value) => value;
        private static void Reject() => throw new System.InvalidOperationException();
        private static int AddOneAndTwo() => new EagerTest_TestClassHelpers_Shop().Add(1, 2);
        private static int SubtractTwoFromThree() => new EagerTest_TestClassHelpers_Shop().Subtract(3, 2);
    }

    public class EagerTest_TestClassHelpers_Shop
    {
        public EagerTest_TestClassHelpers_Order PlaceOrder(string item) => new EagerTest_TestClassHelpers_Order(item);
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
    }

    public class EagerTest_TestClassHelpers_Order
    {
        public EagerTest_TestClassHelpers_Order(string name) { Name = name; }
        public string Name { get; }
        public int Count => 1;
    }
}