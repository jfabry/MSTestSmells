using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.UnknownTest
{
    [TestClass]
    public class UnknownTestUnitTests
    {
        private const string Smell = "UnknownTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SimpleUnknownTest() =>
            VerifyAsync(Smell, Source("SimpleUnknownTest.cs"),
                Diag(Smell, At(12, 21, 12, 32), "TestMethod1"));

        [TestMethod]
        public Task TestWithAssertion() =>
            VerifyAsync(Smell, Source("TestWithAssertion.cs"));

        // HelperAssert counts as an assertion because its name contains "assert".
        [TestMethod]
        public Task TestWithHelperAssertion() =>
            VerifyAsync(Smell, Source("TestWithHelperAssertion.cs"));

        // MyTestFunction is only recognised as an assertion because the option lists it.
        [TestMethod]
        public Task TestWithHelperAssertionInOptions() =>
            VerifyWithOptionsAsync(Smell, Source("TestWithHelperAssertionInOptions.cs"),
                "dotnet_diagnostic.UnknownTest.CustomAssertions = MyTestFunction, YourTestFunction");
    }
}
