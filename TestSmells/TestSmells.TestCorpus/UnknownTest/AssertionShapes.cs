using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_AssertionShapes
    {
        private static int Divide(int a, int b) => a / b;

        // Checking that something throws is the assertion
        [TestMethod]
        public void ThrowsExceptionIsTheAssertion()
        {
            Assert.ThrowsException<DivideByZeroException>(() => Divide(1, 0));
        }

        [TestMethod]
        public async Task ThrowsExceptionAsyncIsTheAssertion()
        {
            await Assert.ThrowsExceptionAsync<DivideByZeroException>(() => Task.Run(() => Divide(1, 0)));
        }

        [TestMethod]
        public void AnAssertionInALambda()
        {
            Action check = () => Assert.IsTrue(true);
            check();
        }

        // Whether the local function is called does not matter: that would take data flow (UT-03)
        [TestMethod]
        public void AnAssertionInALocalFunctionThatIsNeverCalled()
        {
#pragma warning disable CS8321 // never used, on purpose
            void Later() { Assert.IsTrue(true); }
#pragma warning restore CS8321
        }

        [TestMethod]
        public void UsingStaticAssertion()
        {
            IsTrue(true);
        }

        // No assertion in it, only a lambda that does something else
        [TestMethod]
        public void ALambdaWithoutAnAssertion()
        {
            Action show = () => Console.Write(1);
            show();
        }
    }
}