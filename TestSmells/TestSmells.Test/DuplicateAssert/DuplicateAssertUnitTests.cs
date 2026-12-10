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
        // Bug: the equivalence check uses IsEquivalentTo(..., topLevel: true), which ignores the bodies of block lambdas, so these two
        // assertions, which run different code, are reported as duplicates.
        [TestMethod, TestCategory("KnownBug")]
        public Task BlockLambdasWithDifferentBodiesAreNotDuplicates() =>
            VerifyAsync(Smell, Source("BlockLambdas.cs"));

        // Bug: the assertions are sorted by the text of their location ("SourceFile(path[951..972))"), so an assertion at offset
        // 1008 sorts before one at offset 951. The group's first assertion, the primary location, the line list and the additional
        // locations then come out in the wrong order.
        // Expected: source order. The corpus file's filler comment puts the first assertion at offset 951 and the second one at 1008
        // (a few characters more with CRLF line endings, which changes nothing: the first is still below 1000, the second above).
        [TestMethod, TestCategory("KnownBug")]
        public Task AssertionsAcrossAThousandCharactersAreInSourceOrder() =>
            VerifyAsync(Smell, Source("AssertionsAcrossAThousandCharacters.cs"),
                Diag(Smell, At(21, 13, 21, 34), "TestMethod1", "21, 23")
                    .WithAdditionalLocation(At(16, 21, 16, 32))  // method name
                    .WithAdditionalLocation(At(21, 13, 21, 34))  // 1st assert
                    .WithAdditionalLocation(At(23, 13, 23, 34))); // 2nd assert
    }
}
