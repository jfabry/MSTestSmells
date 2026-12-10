using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using EmptyTestCodeFix = TestSmells.EmptyTest.EmptyTestCodeFixProvider;

namespace TestSmells.Test.EmptyTest
{
    [TestClass]
    public class EmptyTestUnitTests
    {
        private const string Smell = "EmptyTest";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task EmptyTestReported() =>
            VerifyAsync(Smell, Source("Emptytest.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        [TestMethod]
        public Task EmptyTestWithCommentReported() =>
            VerifyAsync(Smell, Source("EmptyTestWithComments.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        [TestMethod]
        public Task NotEmptyTestNotReported() =>
            VerifyAsync(Smell, Source("TestNotEmpty.cs"));

        // A test whose body is an expression (`=> ...`) has no block, but it does something, so it is not empty.
        [TestMethod]
        public Task ExpressionBodiedTestNotReported() =>
            VerifyAsync(Smell, Source("TestNotEmptyExpressionBody.cs"));

        [TestMethod]
        public Task EmptyMethodNotTestMethodNotReported() =>
            VerifyAsync(Smell, Source("NotTestMethod.cs"));

        [TestMethod]
        public Task EmptyTestNotTestClassNotReported() =>
            VerifyAsync(Smell, Source("EmptyTestNotTestClass.cs"));

        [TestMethod]
        public Task EmptyTestFixed() =>
            VerifyFixAsync<EmptyTestCodeFix>(Smell, Source("Emptytest.cs"), FixSource("EmptytestFixed.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        [TestMethod]
        public Task EmptyTestWithCommentFixed() =>
            VerifyFixAsync<EmptyTestCodeFix>(Smell, Source("EmptyTestWithComments.cs"), FixSource("EmptyTestWithCommentsFixed.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));
        // Bug: the attribute must be exactly TestMethodAttribute. [DataTestMethod] derives from it but does not match, so these tests
        // are not analyzed at all (here: the empty body is not reported).
        // Expected: a [DataTestMethod] is a test method like a [TestMethod].
        [TestMethod, TestCategory("KnownBug")]
        public Task DataTestMethodIsATestMethod() =>
            VerifyAsync(Smell, Source("DataTestMethod.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1"));
    }
}
