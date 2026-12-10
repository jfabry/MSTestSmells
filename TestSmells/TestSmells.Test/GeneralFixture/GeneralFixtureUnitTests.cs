using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.GeneralFixture
{
    [TestClass]
    public class GeneralFixtureUnitTests
    {
        private const string Smell = "GeneralFixture";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task TestClass() =>
            VerifyAsync(Smell, Source("TestClass.cs"),
                Diag(Smell, At(16, 13, 16, 27), "field_num1", "TestMethod"),
                Diag(Smell, At(19, 13, 19, 34), "field_num2", "TestMethod"));

        [TestMethod]
        public Task NoFieldsUsed() =>
            VerifyAsync(Smell, Source("NoFieldsUsed.cs"),
                Diag(Smell, At(16, 13, 16, 27), "field_num1", "TestMethod"),
                Diag(Smell, At(16, 13, 16, 27), "field_num1", "TestMethod1"),
                Diag(Smell, At(17, 13, 17, 27), "field_num2", "TestMethod"),
                Diag(Smell, At(17, 13, 17, 27), "field_num2", "TestMethod1"),
                Diag(Smell, At(18, 13, 18, 27), "field_num3", "TestMethod"),
                Diag(Smell, At(18, 13, 18, 27), "field_num3", "TestMethod1"));

        [TestMethod]
        public Task AllFieldsUsed() =>
            VerifyAsync(Smell, Source("AllFieldsUsed.cs"));

        // An assignment to a field of another class in the [TestInitialize] method is not a fixture field of the test class: the tests
        // can never use it, so it is not reported as unused.
        [TestMethod]
        public Task AssignmentToAFieldOfAnotherClassIsNotAFixtureField() =>
            VerifyAsync(Smell, Source("FieldOfAnotherClass.cs"));

        // Fields inherited from a base class are fixture fields too: each test is reported for the assignment of the inherited
        // or declared field that it does not use.
        [TestMethod]
        public Task AssignmentToAnInheritedFieldIsAFixtureField() =>
            VerifyAsync(Smell, Source("InheritedField.cs"),
                Diag(Smell, At(18, 13, 18, 27), "field_num1", "TestMethod1"),
                Diag(Smell, At(19, 13, 19, 27), "field_num2", "TestMethod2"));

        // Overloaded tests are analyzed separately. Each of the two "Same" tests leaves a different field unused, and both are reported
        // (the tests used to be recorded under their name, so only the first overload analyzed counted). The second one is a
        // [DataTestMethod], which is a test method too.
        [TestMethod]
        public Task OverloadedTestsAreAnalyzedSeparately() =>
            VerifyAsync(Smell, Source("OverloadedTests.cs"),
                Diag(Smell, At(14, 13, 14, 27), "field_num1", "Same"),
                Diag(Smell, At(15, 13, 15, 27), "field_num2", "Same"));
    }
}
