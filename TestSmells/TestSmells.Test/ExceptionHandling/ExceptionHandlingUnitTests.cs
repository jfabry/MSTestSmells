using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.ExceptionHandling
{
    [TestClass]
    public class ExceptionHandlingUnitTests
    {
        private const string Smell = "ExceptionHandling";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task TryCatch() =>
            VerifyAsync(Smell, Source("TryCatch.cs"),
                Diag(Smell, At(16, 13, 23, 14), "TestMethod1", "handles exceptions"));

        [TestMethod]
        public Task Throw() =>
            VerifyAsync(Smell, Source("Throw.cs"),
                Diag(Smell, At(19, 13, 19, 53), "TestMethod1", "throws an exception"));

        // With a catch, a finally does not change anything.
        [TestMethod]
        public Task TryCatchFinally() =>
            VerifyAsync(Smell, Source("TryCatchFinally.cs"),
                Diag(Smell, At(16, 13, 27, 14), "TestMethod1", "handles exceptions"));

        // A try with a finally and no catch is cleanup, it does not handle an exception (EH-01).
        [TestMethod]
        public Task TryFinallyNotReported() =>
            VerifyAsync(Smell, Source("TryFinally.cs"));

        // Only the try that has a catch is reported, not the try/finally inside it.
        [TestMethod]
        public Task TryFinallyInsideTryCatchOnlyTheOuterReported() =>
            VerifyAsync(Smell, Source("TryFinallyInsideTryCatch.cs"),
                Diag(Smell, At(14, 13, 28, 14), "TestMethod1", "handles exceptions"));

        // The action of Assert.ThrowsException(Async) is meant to throw: that is what the smell asks for instead of a try/catch (EH-02).
        // Throw statements and expressions, in a block or an expression body, nested lambdas, async actions.
        [TestMethod]
        public Task ThrowInThrowsExceptionActionNotReported() =>
            VerifyAsync(Smell, Source("ThrowsExceptionLambdas.cs"));

        // A throw in a lambda that is not the action of ThrowsException is reported, like any other (the expression, not a statement).
        [TestMethod]
        public Task ThrowInOtherLambdaReported() =>
            VerifyAsync(Smell, Source("ThrowInOtherLambda.cs"),
                Diag(Smell, At(14, 28, 14, 67), "TestMethod1", "throws an exception"));

        // `throw new NotImplementedException()` is what the code fix of EmptyTest writes, and it says the test is not written yet: it
        // would otherwise trade an EmptyTest warning for an ExceptionHandling one (EH-02).
        [TestMethod]
        public Task ThrowNotImplementedExceptionNotReported() =>
            VerifyAsync(Smell, Source("NotImplemented.cs"));

        [TestMethod]
        public Task CleanTest() =>
            VerifyAsync(Smell, Source("CleanTest.cs"));
    }
}
