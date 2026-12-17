using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_LambdaInInit
    {
        private int field_num1;
        private Action callback;

        [TestInitialize]
        public void Init()
        {
            callback = () => { field_num1 = 5; };
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsNotNull(callback);
        }
    }
}