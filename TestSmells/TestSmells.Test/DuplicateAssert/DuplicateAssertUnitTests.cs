using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.DuplicateAssert
{
    [TestClass]
    public class DuplicateAssertUnitTests
    {
        private const string Smell = "DuplicateAssert";

        private static string Source(string file) => Corpus.Read(Smell, file);

        // In every diagnostic below: the primary location is the first duplicate assertion; the additional locations are
        // the test method's name, then each of the duplicate assertions.

        [TestMethod]
        public Task SimpleDuplicateAssert() =>
            VerifyAsync(Smell, Source("SimpleDuplicateAssert.cs"),
                Diag(Smell, At(16, 13, 16, 34), "TestMethod1", "16, 18")
                    .WithAdditionalLocation(At(11, 21, 11, 32))  // method name
                    .WithAdditionalLocation(At(16, 13, 16, 34))  // 1st assert
                    .WithAdditionalLocation(At(18, 13, 18, 34))); // 2nd assert

        // Two duplicate assertions followed by a unique assertion.
        [TestMethod]
        public Task DuplicateAndNot() =>
            VerifyAsync(Smell, Source("DuplicateAndNot.cs"),
                Diag(Smell, At(16, 13, 16, 34), "TestMethod1", "16, 18")
                    .WithAdditionalLocation(At(11, 21, 11, 32))  // method name
                    .WithAdditionalLocation(At(16, 13, 16, 34))  // 1st assert
                    .WithAdditionalLocation(At(18, 13, 18, 34))); // 2nd assert

        [TestMethod]
        public Task CommentDifference() =>
            VerifyAsync(Smell, Source("CommentDifference.cs"),
                Diag(Smell, At(16, 13, 16, 34), "TestMethod1", "16, 18")
                    .WithAdditionalLocation(At(11, 21, 11, 32))
                    .WithAdditionalLocation(At(16, 13, 16, 34))
                    .WithAdditionalLocation(At(18, 13, 18, 70)));

        [TestMethod]
        public Task DifferentArguments() =>
            VerifyAsync(Smell, Source("DifferentArguments.cs"));

        [TestMethod]
        public Task DifferentMethods() =>
            VerifyAsync(Smell, Source("DifferentMethods.cs"));

        [TestMethod]
        public Task DoubleDiagnostic() =>
            VerifyAsync(Smell, Source("DoubleDiagnostic.cs"),
                Diag(Smell, At(16, 13, 16, 34), "TestMethod1", "16, 18")
                    .WithAdditionalLocation(At(11, 21, 11, 32))  // method name
                    .WithAdditionalLocation(At(16, 13, 16, 34))  // 1st assert
                    .WithAdditionalLocation(At(18, 13, 18, 34)), // 2nd assert
                Diag(Smell, At(20, 13, 20, 46), "TestMethod1", "20, 22")
                    .WithAdditionalLocation(At(11, 21, 11, 32))
                    .WithAdditionalLocation(At(20, 13, 20, 46))
                    .WithAdditionalLocation(At(22, 13, 22, 46)));

        [TestMethod]
        public Task WhitespaceDifference() =>
            VerifyAsync(Smell, Source("WhitespaceDifference.cs"),
                Diag(Smell, At(16, 13, 16, 44), "TestMethod1", "16, 18")
                    .WithAdditionalLocation(At(11, 21, 11, 32))
                    .WithAdditionalLocation(At(16, 13, 16, 44))
                    .WithAdditionalLocation(At(18, 16, 18, 43)));
    }
}
