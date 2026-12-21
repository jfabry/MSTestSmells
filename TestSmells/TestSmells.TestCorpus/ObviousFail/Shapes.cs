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

        // The comparisons of a value with itself are found in the same places
        [TestMethod]
        public async Task IdenticalArguments()
        {
            Action check = () => Assert.AreNotEqual(1, 1);
            void Later() { Assert.AreNotSame("a", "a"); }
            check();
            Later();
            AreNotEqual(2, 2);
            await Task.Delay(0);
            Assert.AreNotEqual(3, 3, "after an await");
        }
    }
}