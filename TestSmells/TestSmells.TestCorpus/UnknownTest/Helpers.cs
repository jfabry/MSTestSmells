using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    public class UnknownTest_Helpers_Base
    {
        protected void CheckInTheBase()
        {
            Assert.IsTrue(true);
        }
    }

    public static class UnknownTest_Helpers_Other
    {
        public static void Check()
        {
            Assert.IsTrue(true);
        }

        public static void Validate()
        {
        }
    }

    [TestClass]
    public class UnknownTest_Helpers : UnknownTest_Helpers_Base
    {
        private static void Check()
        {
            Assert.IsTrue(true);
        }

        private void CheckIndirectly()
        {
            Check();
        }

        private static void CheckItem(object item) => Assert.IsNotNull(item);

        private static void Expect() => UnknownTest_Helpers_Other.Validate();

        private void GoRound(int times)
        {
            if (times > 0) { GoRound(times - 1); }
        }

        [TestMethod]
        public void CallsAHelper()
        {
            Check();
        }

        [TestMethod]
        public void CallsThroughAnotherHelper()
        {
            CheckIndirectly();
        }

        [TestMethod]
        public void CallsAHelperOfTheBaseClass()
        {
            CheckInTheBase();
        }

        [TestMethod]
        public void PassesAHelperOn()
        {
            new List<object> { 1 }.ForEach(CheckItem);
        }

        [TestMethod]
        public void PassesAnAssertionOn()
        {
            new List<object> { 1 }.ForEach(Assert.IsNotNull);
        }

        [TestMethod]
        public void CallsAHelperWithACustomAssertion()
        {
            Expect();
        }

        [TestMethod]
        public void CallsAHelperWithoutAnAssertion()
        {
            GoRound(1);
        }

        [TestMethod]
        public void CallsAMethodOfAnotherClass()
        {
            UnknownTest_Helpers_Other.Check();
        }
    }
}