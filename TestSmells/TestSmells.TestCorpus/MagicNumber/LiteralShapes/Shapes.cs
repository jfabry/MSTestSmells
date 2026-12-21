using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class MagicNumber_LiteralShapes_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            var x = 1;
            Action check = () => Assert.AreEqual(5, x);
            void Later() { Assert.AreNotEqual(6, x); }
            check();
            Later();
        }

        [TestMethod]
        public void UsingStatic()
        {
            var x = 1;
            AreEqual(5, x);
        }

        [TestMethod]
        public async Task AfterAnAwait()
        {
            var x = 1;
            await Task.Delay(0);
            Assert.AreEqual(5, x);
        }
    }
}