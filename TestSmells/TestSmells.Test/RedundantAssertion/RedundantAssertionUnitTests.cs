using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.RedundantAssertion
{
    [TestClass]
    public class RedundantAssertionUnitTests
    {
        private const string Smell = "RedundantAssertion";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SameIdentifier() =>
            VerifyAsync(Smell, Source("SameIdentifier.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "AreEqual"));

        [TestMethod]
        public Task Different() =>
            VerifyAsync(Smell, Source("Different.cs"));

        [TestMethod]
        public Task SameButWithComments() =>
            VerifyAsync(Smell, Source("SameButWithComments.cs"),
                Diag(Smell, At(13, 13, 13, 44), "TestMethod1", "AreEqual"));

        [TestMethod]
        public Task SameMethod() =>
            VerifyAsync(Smell, Source("SameMethod.cs"),
                Diag(Smell, At(13, 13, 13, 54), "TestMethod1", "AreEqual"));

        [TestMethod]
        public Task Contains() =>
            VerifyAsync(Smell, Source("Contains.cs"),
                Diag(Smell, At(13, 13, 13, 40), "TestMethod1", "Contains"));

        [TestMethod]
        public Task AreNotEqual() =>
            VerifyAsync(Smell, Source("AreNotEqual.cs"),
                Diag(Smell, At(13, 13, 13, 37), "TestMethod1", "AreNotEqual"));

        [TestMethod]
        public Task IsSubsetOf() =>
            VerifyAsync(Smell, Source("IsSubsetOf.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "AreEqual"));
        // Bug: same cause as in DuplicateAssert: the two arguments run different code, but their block lambda bodies are ignored.
        [TestMethod, TestCategory("KnownBug")]
        public Task ArgumentsWithDifferentBlockLambdasAreNotRedundant() =>
            VerifyAsync(Smell, Source("BlockLambdas.cs"));

        // Bug: the argument names take part in the comparison (the syntax is an ArgumentSyntax, "expected: x" is not "actual: x"), so
        // named arguments hide the redundancy. A parenthesized argument loses its name, so there the same call is reported, and the
        // result depends on how the call is written.
        // Expected: names do not matter.
        [TestMethod, TestCategory("KnownBug")]
        public Task NamedArgumentsAreComparedByTheirValues() =>
            VerifyAsync(Smell, Source("NamedArguments.cs"),
                Diag(Smell, At(12, 13, 12, 52), "TestMethod1", "AreEqual"));
    }
}
