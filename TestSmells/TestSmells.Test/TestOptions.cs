using System;
using System.Linq;
using TestSmells.Compendium;

namespace TestSmells.Test
{
    internal static class TestOptions
    {
        /// <summary>
        /// Builds an <c>.editorconfig</c> (to be added to a test's <c>TestState.AnalyzerConfigFiles</c>) that enables only the
        /// smell named by <paramref name="diagnosticName"/> and switches every other <c>AnalyzerCompendium</c> smell off.
        /// </summary>
        /// <remarks>
        /// All smells except <c>GeneralFixture</c> run inside the single <c>AnalyzerCompendium</c> analyzer, so a test that
        /// targets one smell would otherwise also get diagnostics from all the others and fail with unexpected results.
        /// The list of smells is read from the analyzer's own <c>SupportedDiagnostics</c>, so a newly added smell is covered
        /// automatically. An unknown <paramref name="diagnosticName"/> throws, which catches typos.
        /// <c>GeneralFixture</c> is intentionally not covered: it is a standalone analyzer that the Compendium tests never load.
        /// </remarks>
        /// <param name="diagnosticName">The diagnostic ID to keep enabled, e.g. <c>"MagicNumber"</c>.</param>
        public static (string filename, string content) EnableSingleDiagnosticForCompendium(string diagnosticName)
        {
            var ids = new AnalyzerCompendium().SupportedDiagnostics.Select(d => d.Id).ToArray();
            if (!ids.Contains(diagnosticName))
            {
                throw new ArgumentException($"'{diagnosticName}' is not a Compendium diagnostic. Known: {string.Join(", ", ids)}", nameof(diagnosticName));
            }

            var severities = ids.Select(id => $"dotnet_diagnostic.{id}.severity = {(id == diagnosticName ? "warning" : "none")}");
            return ("/.editorconfig", "root = true\n[*.cs]\n" + string.Join("\n", severities) + "\n");
        }
    }
}