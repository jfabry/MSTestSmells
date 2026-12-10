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
        // Bug: every assignment to a field in the [TestInitialize] method counts, also to a field of another class, which the test
        // can never "use" as a fixture field, so it is reported as unused.
        // Expected: only the fields of the test class itself.
        [TestMethod, TestCategory("KnownBug")]
        public Task AssignmentToAFieldOfAnotherClassIsNotAFixtureField() =>
            VerifyAsync(Smell, Source("FieldOfAnotherClass.cs"));
    }
}
