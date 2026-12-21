using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    // A [TestClass] and a [TestMethod] of the project's own, derived from the ones of MSTest
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class TestMethodFinder_CustomTestClass_ClassAttribute : TestClassAttribute
    {
    }

    [System.AttributeUsage(System.AttributeTargets.Method)]
    public sealed class TestMethodFinder_CustomTestClass_MethodAttribute : TestMethodAttribute
    {
    }

    [TestMethodFinder_CustomTestClass_Class]
    public class TestMethodFinder_CustomTestClass
    {
        [TestMethodFinder_CustomTestClass_Method]
        public void CustomMethod()
        {
        }

        [TestMethod]
        public void PlainMethod()
        {
        }
    }
}