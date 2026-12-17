using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace Corpus
{
    [TestClass]
    public class ExceptionHandling_ThrowsExceptionLambdas
    {
        // A throw expression as the body of the action.
        [TestMethod]
        public void TestMethod1()
        {
            Assert.ThrowsException<InvalidOperationException>(() => throw new InvalidOperationException());
        }

        // A throw statement in a block body.
        [TestMethod]
        public void TestMethod2()
        {
            Assert.ThrowsException<InvalidOperationException>(() =>
            {
                throw new InvalidOperationException();
            });
        }

        // A throw in a lambda inside the action.
        [TestMethod]
        public void TestMethod3()
        {
            Assert.ThrowsException<InvalidOperationException>(() =>
            {
                Action inner = () => throw new InvalidOperationException();
                inner();
            });
        }

        // The async variant.
        [TestMethod]
        public async Task TestMethod4()
        {
            await Assert.ThrowsExceptionAsync<InvalidOperationException>(async () =>
            {
                await Task.Yield();
                throw new InvalidOperationException();
            });
        }
    }
}