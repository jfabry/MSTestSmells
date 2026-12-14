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

        // Assertions with a dynamic argument are collected too and compared by their syntax like the others.
        [TestMethod]
        public Task DuplicateDynamicAssertions() =>
            VerifyAsync(Smell, Source("DynamicAssertion.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "13, 14")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(13, 13, 13, 34))  // 1st assert
                    .WithAdditionalLocation(At(14, 13, 14, 34))); // 2nd assert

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

        // Assertions that differ only in the body of a block lambda run different code, so they are not duplicates.
        [TestMethod]
        public Task BlockLambdasWithDifferentBodiesAreNotDuplicates() =>
            VerifyAsync(Smell, Source("BlockLambdas.cs"));

        // The assertions are reported in source order, also when their offsets do not have the same number of digits (a sort on the text
        // of their locations puts 1008 before 951). The corpus file's filler comment puts the first assertion at offset 951 and the
        // second one at 1008 (a few characters more with CRLF line endings, which changes nothing: the first is still below 1000, the
        // second above).
        [TestMethod]
        public Task AssertionsAcrossAThousandCharactersAreInSourceOrder() =>
            VerifyAsync(Smell, Source("AssertionsAcrossAThousandCharacters.cs"),
                Diag(Smell, At(21, 13, 21, 34), "TestMethod1", "21, 23")
                    .WithAdditionalLocation(At(16, 21, 16, 32))  // method name
                    .WithAdditionalLocation(At(21, 13, 21, 34))  // 1st assert
                    .WithAdditionalLocation(At(23, 13, 23, 34))); // 2nd assert
    }
}
