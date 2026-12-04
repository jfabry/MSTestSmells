using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using TestSmells.Compendium;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test
{
    /// <summary>
    /// Smoke test shared by all Compendium smells. They all run inside the one <see cref="AnalyzerCompendium"/> analyzer, so a single
    /// "empty program" test covers them; there is no need for one per smell. (<c>GeneralFixture</c> is a separate analyzer and has its own.)
    /// </summary>
    [TestClass]
    public class EmptyProgramUnitTests
    {
        [TestMethod]
        public Task AllCompendiumSmellsOnEmptyProgram() =>
            VerifyEmptyProgramAsync<AnalyzerCompendium>();
    }
}
