using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnitTest
    {
        [TestMethod]
        public void TestMethod()
        {
            int[] _cart = new int[3];
            var actualCount = _cart.Length;
            Assert.AreEqual(3, _cart.Length);
            Assert.AreEqual(2, _cart.GetUpperBound(0));
            Assert.AreEqual(3, actualCount);
            Assert.AreNotEqual(7, _cart.GetHashCode());
            Assert.IsTrue(_cart is { Length: 4 });
            Assert.IsTrue((long)_cart.Rank == 5);
            Assert.AreEqual(8, 9);
            Assert.AreEqual(6, _cart[1]);
        }
    }
}