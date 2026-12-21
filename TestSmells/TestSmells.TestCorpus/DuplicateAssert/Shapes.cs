using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class DuplicateAssert_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            Action check = () => Assert.AreEqual(1, 1);
            void Later() { Assert.AreEqual(1, 1); }
            check();
            Later();
        }

        [TestMethod]
        public void UsingStaticAndQualified()
        {
            var x = 1;
            AreEqual(x, 1);
            Assert.AreEqual(x, 1);
        }

        [TestMethod]
        public async Task AfterAnAwait()
        {
            await Task.Delay(0);
            Assert.AreEqual(1, 1);
            Assert.AreEqual(1, 1);
        }
    }
}