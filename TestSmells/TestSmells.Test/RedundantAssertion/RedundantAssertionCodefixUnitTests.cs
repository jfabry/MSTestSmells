using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using RedundantAssertionCodeFix = TestSmells.RedundantAssertion.RedundantAssertionCodeFixProvider;

namespace TestSmells.Test.RedundantAssertion
{
    [TestClass]
    public class RedundantAssertionCodefixUnitTests
    {
        private const string Smell = "RedundantAssertion";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task SameIdentifier() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, Source("SameIdentifier.cs"), FixSource("SameIdentifierFixed.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "AreEqual", "identical arguments"));

        // The assertions that can only pass are removed too (RA-03).
        [TestMethod]
        public Task TautologiesAreRemoved() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, FixSource("Tautology.cs"), FixSource("TautologyFixed.cs"),
                Diag(Smell, At(12, 13, 12, 32), "TestMethod1", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(13, 13, 13, 32), "TestMethod1", "IsNull", "a constant that always passes"));

        // The assertion sits between `#if` and `#endif`: the directives stay, so the file still compiles (the fix used to remove the `#if`
        // with the statement and leave the `#endif` alone, RA-05).
        [TestMethod]
        public Task DirectivesAroundTheAssertionStayBalanced() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, FixSource("Directive.cs"), FixSource("DirectiveFixed.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "AreEqual", "identical arguments"));

        // An assertion that is the body of an `if` (or follows a label) cannot be removed without changing the statement around it, and
        // removing it used to throw (RA-04), so the fix is not offered there: the source stays as it is.
        [TestMethod]
        public Task NoFixForAnEmbeddedStatement() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, FixSource("EmbeddedStatement.cs"), FixSource("EmbeddedStatement.cs"),
                Diag(Smell, At(13, 17, 13, 38), "TestMethod1", "AreEqual", "identical arguments"));

        [TestMethod]
        public Task DeletesComments() =>
            VerifyFixAsync<RedundantAssertionCodeFix>(Smell, Source("SameButWithComments.cs"), FixSource("SameButWithCommentsFixed.cs"),
                Diag(Smell, At(13, 13, 13, 44), "TestMethod1", "AreEqual", "identical arguments"));
    }
}
