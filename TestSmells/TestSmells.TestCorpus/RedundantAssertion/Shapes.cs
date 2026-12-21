using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class RedundantAssertion_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            var x = 1;
            Action check = () => Assert.AreEqual(x, x);
            void Later() { Assert.IsTrue(true); }
            check();
            Later();
        }

        [TestMethod]
        public void UsingStatic()
        {
            var x = 1;
            AreEqual(x, x);
        }

        [TestMethod]
        public async Task AfterAnAwait()
        {
            var x = 1;
            await Task.Delay(0);
            Assert.AreEqual(x, x);
        }
    }
}