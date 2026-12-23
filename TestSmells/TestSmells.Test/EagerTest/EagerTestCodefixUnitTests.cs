using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using EagerTestCodeFix = TestSmells.EagerTest.EagerTestCodeFixProvider;

namespace TestSmells.Test.EagerTest
{
    [TestClass]
    public class EagerTestCodefixUnitTests
    {
        private const string Smell = "EagerTest";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        // In every diagnostic below: the primary location is the test method's name; the additional locations are the
        // test method's name again, then each assertion.

        [TestMethod]
        public Task SimpleEagerTest() =>
            VerifyFixAsync<EagerTestCodeFix>(Smell, Source("SimpleEagerTest.cs"), FixSource("SimpleEagerTestFixed.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(15, 13, 15, 41))  // 1st assert
                    .WithAdditionalLocation(At(16, 13, 16, 39))); // 2nd assert

        [TestMethod]
        public Task LocalVarEagerTest() =>
            VerifyFixAsync<EagerTestCodeFix>(Smell, Source("LocalVarEagerTest.cs"), FixSource("LocalVarEagerTestFixed.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(18, 13, 18, 31))  // 1st assert
                    .WithAdditionalLocation(At(19, 13, 19, 31))); // 2nd assert

        [TestMethod]
        public Task MultipleArguments() =>
            VerifyFixAsync<EagerTestCodeFix>(Smell, FixSource("MultipleArguments.cs"), FixSource("MultipleArgumentsFixed.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(16, 13, 16, 67))  // 1st assert
                    .WithAdditionalLocation(At(17, 13, 17, 64))); // 2nd assert

        // Subset assertions split like the others: in each new test the other assertion is reduced to the call in it.
        [TestMethod]
        public Task SubsetAssertionsAreSplit() =>
            VerifyFixAsync<EagerTestCodeFix>(Smell, FixSource("SubsetAssertionsSplit.cs"), FixSource("SubsetAssertionsSplitFixed.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Search, Recent")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(15, 13, 15, 60))  // 1st assert
                    .WithAdditionalLocation(At(16, 13, 16, 60))); // 2nd assert

        [TestMethod]
        public Task LocalVarEagerTestTrivia() =>
            VerifyFixAsync<EagerTestCodeFix>(Smell, FixSource("LocalVarEagerTestTrivia.cs"), FixSource("LocalVarEagerTestTriviaFixed.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(18, 13, 18, 36))  // 1st assert
                    .WithAdditionalLocation(At(19, 13, 19, 31))); // 2nd assert
    }
}
