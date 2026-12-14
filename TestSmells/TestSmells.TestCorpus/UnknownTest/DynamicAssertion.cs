using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_DynamicAssertion
    {

        // The overload of a call with a dynamic argument is chosen at run time, so the call is recognized by type and name
        [TestMethod]
        public void DynamicAssertion()
        {
            dynamic d = 1;
            Assert.AreEqual(1, d);
        }

        [TestMethod]
        public void DynamicStringAssertion()
        {
            dynamic d = "text";
            StringAssert.Contains(d, "ex");
        }

        // A dynamic call to a method with "assert" in its name counts, like any other call
        [TestMethod]
        public void DynamicHelperAssertion()
        {
            dynamic d = new UnknownTest_DynamicAssertion_Checker();
            d.AssertValid();
        }

        // Not an assertion, so the test has none
        [TestMethod]
        public void DynamicCallThatIsNotAnAssertion()
        {
            dynamic d = "text";
            d.ToString();
        }
    }

    public class UnknownTest_DynamicAssertion_Checker
    {
        public void AssertValid() { }
    }
}