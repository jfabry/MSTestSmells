using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_Tautologies
    {
        private const bool Enabled = true;

        [TestMethod]
        public void TestMethod1()
        {
            var x = 2;
            bool? unknown = true;
            object nothing = null;
            Assert.IsTrue(true);
            Assert.IsFalse(false);
            Assert.IsTrue(1 < 2);
            Assert.IsFalse(!true);
            Assert.IsTrue(Enabled);
            Assert.IsTrue((bool?)true);
            Assert.IsTrue(true, "with a message");
            Assert.IsNull(null);
            Assert.IsNull((string)null);
            Assert.IsNull(default(object));
            Assert.IsTrue(x > 1);
            Assert.IsFalse(x > 3);
            Assert.IsTrue(unknown);
            Assert.IsNull(nothing);
            Assert.IsNotNull(new object());
        }
    }
}