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
            const int expectedLength = 3;
            Assert.AreEqual(expectedLength, _cart.Length);
            const int expectedUpperBound = 2;
            Assert.AreEqual(expectedUpperBound, _cart.GetUpperBound(0));
            const int expectedCount = 3;
            Assert.AreEqual(expectedCount, actualCount);
            const int notExpectedHashCode = 7;
            Assert.AreNotEqual(notExpectedHashCode, _cart.GetHashCode());
            const int expectedLength1 = 4;
            Assert.IsTrue(_cart is { Length: expectedLength1 });
            const int expectedRank = 5;
            Assert.IsTrue((long)_cart.Rank == expectedRank);
            const int expected = 8;
            const int actual = 9;
            Assert.AreEqual(expected, actual);
            const int expectedCart = 6;
            Assert.AreEqual(expectedCart, _cart[1]);
        }
    }
}