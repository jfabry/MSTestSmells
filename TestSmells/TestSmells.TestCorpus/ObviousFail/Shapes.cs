using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class ObviousFail_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            Action check = () => Assert.IsTrue(false);
            void Later() { Assert.IsFalse(true); }
            check();
            Later();
        }

        [TestMethod]
        public void UsingStatic()
        {
            IsTrue(false);
        }

        [TestMethod]
        public async Task AfterAnAwait()
        {
            await Task.Delay(0);
            Assert.IsTrue(false);
        }

        // The overloads with a message and format arguments
        [TestMethod]
        public void MessageWithParameters()
        {
            Assert.IsFalse(true, "{0} and {1}", 5, 6);
            Assert.IsTrue(false, "no parameters");
        }
    }
}