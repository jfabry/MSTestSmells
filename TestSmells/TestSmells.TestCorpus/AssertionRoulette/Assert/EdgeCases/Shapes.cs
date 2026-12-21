using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class AssertionRoulette_Assert_EdgeCases_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            Action check = () => Assert.AreEqual(1, 1);
            void Later() { Assert.AreEqual(2, 2); }
            check();
            Later();
        }

        [TestMethod]
        public void UsingStatic()
        {
            AreEqual(1, 1);
            IsTrue(true);
        }

        [TestMethod]
        public async Task AfterAnAwait()
        {
            await Task.Delay(0);
            Assert.AreEqual(1, 1);
            Assert.AreEqual(2, 2);
        }
    }
}