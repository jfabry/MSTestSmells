using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [TestClass]
    public class EagerTest_Shapes
    {
        [TestMethod]
        public void InALambdaAndALocalFunction()
        {
            var counter = new EagerTest_Shapes_Counter();
            Action check = () => Assert.AreEqual(1, counter.Next());
            void Later() { Assert.AreEqual(2, counter.Total()); }
            check();
            Later();
        }

        [TestMethod]
        public void UsingStatic()
        {
            var counter = new EagerTest_Shapes_Counter();
            AreEqual(1, counter.Next());
            AreEqual(1, counter.Total());
        }

        [TestMethod]
        public async Task AfterAnAwait()
        {
            var counter = new EagerTest_Shapes_Counter();
            await Task.Delay(0);
            Assert.AreEqual(1, counter.Next());
            Assert.AreEqual(1, counter.Total());
        }
    }

    public class EagerTest_Shapes_Counter
    {
        private int total;

        public int Next() => ++total;

        public int Total() => total;
    }
}