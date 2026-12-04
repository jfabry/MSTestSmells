using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using GeneralFixtureAnalyzer = TestSmells.GeneralFixture.GeneralFixtureAnalyzer;

namespace TestSmells.Test.GeneralFixture
{
    /// <remarks>
    /// GeneralFixture is not part of the AnalyzerCompendium: it is a standalone analyzer, so these tests use
    /// <see cref="SmellVerifier.VerifyStandaloneAsync{TAnalyzer}"/> (no .editorconfig) instead of <see cref="SmellVerifier.VerifyAsync"/>.
    /// </remarks>
    [TestClass]
    public class GeneralFixtureUnitTests
    {
        private const string Smell = "GeneralFixture";

        private static string Source(string file) => Corpus.Read(Smell, file);

        // Smoke test, same as the shared one for the Compendium (EmptyProgramUnitTests) but for this analyzer.
        [TestMethod]
        public Task EmptyProgram() =>
            VerifyEmptyProgramAsync<GeneralFixtureAnalyzer>();

        [TestMethod]
        public Task TestClass() =>
            VerifyStandaloneAsync<GeneralFixtureAnalyzer>(Source("TestClass.cs"),
                Diag(Smell, At(16, 13, 16, 27), "field_num1", "TestMethod"),
                Diag(Smell, At(19, 13, 19, 34), "field_num2", "TestMethod"));

        [TestMethod]
        public Task NoFieldsUsed() =>
            VerifyStandaloneAsync<GeneralFixtureAnalyzer>(Source("NoFieldsUsed.cs"),
                Diag(Smell, At(16, 13, 16, 27), "field_num1", "TestMethod"),
                Diag(Smell, At(16, 13, 16, 27), "field_num1", "TestMethod1"),
                Diag(Smell, At(17, 13, 17, 27), "field_num2", "TestMethod"),
                Diag(Smell, At(17, 13, 17, 27), "field_num2", "TestMethod1"),
                Diag(Smell, At(18, 13, 18, 27), "field_num3", "TestMethod"),
                Diag(Smell, At(18, 13, 18, 27), "field_num3", "TestMethod1"));

        [TestMethod]
        public Task AllFieldsUsed() =>
            VerifyStandaloneAsync<GeneralFixtureAnalyzer>(Source("AllFieldsUsed.cs"));
    }
}
