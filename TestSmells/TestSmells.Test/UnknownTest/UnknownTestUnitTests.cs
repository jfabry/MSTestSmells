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

        // The keys of an .editorconfig do not depend on case (Roslyn lowers them), so the setting is found under any spelling
        [TestMethod]
        public Task TestWithHelperAssertionInOptionsKeyInLowerCase() =>
            VerifyWithOptionsAsync(Smell, Source("TestWithHelperAssertionInOptions.cs"),
                "dotnet_diagnostic.unknowntest.customassertions = MyTestFunction, YourTestFunction");

        // A call with a dynamic argument is bound at run time: it has no target method and is not an invocation operation, but a
        // dynamic one, which used to be missed (so a test with only such assertions was reported). It is recognized by the type
        // and the name: Assert.AreEqual(1, d), StringAssert.Contains(d, "ex"), a name with "assert" in it. A dynamic call that
        // is none of these is not an assertion.
        [TestMethod]
        public Task DynamicAssertions() =>
            VerifyAsync(Smell, Source("DynamicAssertion.cs"),
                Diag(Smell, At(34, 21, 34, 52), "DynamicCallThatIsNotAnAssertion"));
    }
}
