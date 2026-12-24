using Microsoft.CodeAnalysis.Testing;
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

        // The names are compared without regard to case, like the "assert" in a name and the other settings (UT-05)
        [TestMethod]
        public Task CustomAssertionsAreMatchedWithoutRegardToCase() =>
            VerifyWithOptionsAsync(Smell, Source("TestWithHelperAssertionInOptions.cs"),
                "dotnet_diagnostic.UnknownTest.CustomAssertions = mytestfunction");

        // The attribute is the assertion: [ExpectedException] and any attribute derived from ExpectedExceptionBaseAttribute (UT-01)
        [TestMethod]
        public Task ExpectedExceptionIsTheAssertion() =>
            VerifyAsync(Smell, Source("ExpectedException.cs"),
                Diag(Smell, At(33, 21, 33, 35), "OtherAttribute"),
                Diag(Smell, At(39, 21, 39, 32), "NoAttribute"));

        // An abstract method has no body to look for assertions in; a virtual one of the same class is still checked (UT-04)
        [TestMethod]
        public Task AMethodWithoutABodyIsNotReported() =>
            VerifyAsync(Smell, Source("Abstract.cs"),
                Diag(Smell, At(13, 29, 13, 38), "WithABody"));

        // Debug.Assert and Trace.Assert have "assert" in their name but are not test assertions: the framework is left out of the name rule (UT-03)
        [TestMethod]
        public Task SystemAssertMethodsDoNotCount() =>
            VerifyAsync(Smell, Source("SystemAssertMethods.cs"),
                Diag(Smell, At(11, 21, 11, 32), "DebugAssert"),
                Diag(Smell, At(17, 21, 17, 32), "TraceAssert"));

        // Any other method with "assert" in its name counts, in any case, whatever it returns: it is a heuristic for helper assertions
        [TestMethod]
        public Task AnyOtherNameWithAssertCounts() =>
            VerifyAsync(Smell, Source("NameContainsAssert.cs"));

        // Assert.Fail and Assert.Inconclusive are assertions too (a placeholder test that says so is not an unknown test)
        [TestMethod]
        public Task FailAndInconclusiveAreAssertions() =>
            VerifyAsync(Smell, Source("FailAndInconclusive.cs"));

        // These sources do not compile, so they cannot be corpus files (the corpus project is compiled). A call that does not bind is an
        // invalid operation, not an invocation: the test is not reported for having no assertion while its code is being typed (UT-04).
        private const string UnboundCalls = @"using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_UnboundCalls
    {
        [TestMethod]
        public void UnboundArguments()
        {
            Assert.AreEqual(undefined, undefined);
        }

        [TestMethod]
        public void UnboundMethod()
        {
            DoesNotExist(1);
        }
    }
}";

        [TestMethod]
        public Task UnboundCallsAreNotReported() =>
            VerifyAsync(Smell, UnboundCalls,
                DiagnosticResult.CompilerError("CS0103").WithSpan(11, 29, 11, 38).WithArguments("undefined"),
                DiagnosticResult.CompilerError("CS0103").WithSpan(11, 40, 11, 49).WithArguments("undefined"),
                DiagnosticResult.CompilerError("CS0103").WithSpan(17, 13, 17, 25).WithArguments("DoesNotExist"));

        // A call with a dynamic argument is bound at run time: it has no target method and is not an invocation operation, but a
        // dynamic one, which used to be missed (so a test with only such assertions was reported). It is recognized by the type
        // and the name: Assert.AreEqual(1, d), StringAssert.Contains(d, "ex"), a name with "assert" in it. A dynamic call that
        // is none of these is not an assertion.
        [TestMethod]
        public Task DynamicAssertions() =>
            VerifyAsync(Smell, Source("DynamicAssertion.cs"),
                Diag(Smell, At(34, 21, 34, 52), "DynamicCallThatIsNotAnAssertion"));

        // Debug.Assert is no test assertion when it is called with a dynamic argument either (see SystemAssertMethodsDoNotCount). The
        // compiler warns that such a call may fail at run time, so this cannot be a corpus file (the corpus project builds without warnings).
        private const string DynamicSystemCall = @"using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;

namespace Corpus
{
    [TestClass]
    public class UnknownTest_DynamicSystemCall
    {
        [TestMethod]
        public void DynamicSystemAssert()
        {
            dynamic d = true;
            Debug.Assert(d);
        }
    }
}";

        [TestMethod]
        public Task DynamicSystemAssertDoesNotCount() =>
            VerifyAsync(Smell, DynamicSystemCall,
                Diag(Smell, At(10, 21, 10, 40), "DynamicSystemAssert"));


        // What a test calls to check that something throws is the assertion, and so is one in a lambda, in a local function that nothing calls
        // (UT-03) or through `using static`. Only the test with a lambda that does something else is reported.
        [TestMethod]
        public Task ThrowsExceptionLambdasLocalFunctionsAndUsingStaticAreAssertions() =>
            VerifyAsync(Smell, Source("AssertionShapes.cs"),
                Diag(Smell, At(50, 21, 50, 46), "ALambdaWithoutAnAssertion"));

        // The settings come from the .editorconfig that applies to the file: a section for another file does not make MyTestFunction an assertion,
        // a section for this one does. (The test source is /0/Test0.cs.)
        [TestMethod]
        public Task CustomAssertionsOfAnotherFileDoNotApply() =>
            VerifyWithOptionsAsync(Smell, Source("TestWithHelperAssertionInOptions.cs"),
                "[Elsewhere.cs]\ndotnet_diagnostic.UnknownTest.CustomAssertions = MyTestFunction",
                Diag(Smell, At(20, 21, 20, 32), "TestMethod1"));

        [TestMethod]
        public Task CustomAssertionsOfTheFileApply() =>
            VerifyWithOptionsAsync(Smell, Source("TestWithHelperAssertionInOptions.cs"),
                "[Test0.cs]\ndotnet_diagnostic.UnknownTest.CustomAssertions = MyTestFunction");

        // An assertion in a helper of the test class, or of a base class of it, counts, also through other helpers and when the helper is
        // passed on, like an assertion method that is passed on (CR-30). A method of another class is not a helper.
        [TestMethod]
        public Task AssertionsInHelpersCount() =>
            VerifyAsync(Smell, Source("Helpers.cs"),
                Diag(Smell, At(79, 21, 79, 53), "CallsAHelperWithACustomAssertion"),
                Diag(Smell, At(85, 21, 85, 51), "CallsAHelperWithoutAnAssertion"),
                Diag(Smell, At(91, 21, 91, 47), "CallsAMethodOfAnotherClass"));

        // The CustomAssertions setting applies to the calls in a helper too
        [TestMethod]
        public Task CustomAssertionsInHelpersCount() =>
            VerifyWithOptionsAsync(Smell, Source("Helpers.cs"),
                "dotnet_diagnostic.UnknownTest.CustomAssertions = Validate",
                Diag(Smell, At(85, 21, 85, 51), "CallsAHelperWithoutAnAssertion"),
                Diag(Smell, At(91, 21, 91, 47), "CallsAMethodOfAnotherClass"));

        // Known limit: the code of a base class in another project cannot be read, so its assertions are not seen
        [TestMethod]
        public Task AHelperOfABaseClassInAnotherProjectIsNotFollowed() =>
            VerifyWithLibraryAsync(Smell, Source("ClassWithABaseInALibrary.cs"), Source("BaseInALibrary.cs"),
                Diag(Smell, At(9, 21, 9, 47), "CallsAHelperOfTheBaseClass"));
    }
}
