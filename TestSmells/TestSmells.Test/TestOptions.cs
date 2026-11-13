using Microsoft.VisualStudio.ApplicationInsights.DataContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestSmells.Test
{
    internal class TestOptions
    {
        /// <summary>
        /// Builds an <c>.editorconfig</c> (to be added to a test's <c>TestState.AnalyzerConfigFiles</c>) that enables only the
        /// smell named by <paramref name="diagnosticName"/> and switches every other <c>AnalyzerCompendium</c> smell off.
        /// </summary>
        /// <remarks>
        /// All smells except <c>GeneralFixture</c> run inside the single <c>AnalyzerCompendium</c> analyzer, so a test that
        /// targets one smell would otherwise also get diagnostics from all the others and fail with unexpected results.
        /// The listed smell gets severity <c>warning</c>; every other listed smell gets <c>none</c>.
        /// <para>
        /// A smell that is NOT listed below keeps its default severity (warning) and therefore stays enabled in every
        /// test. <b>When you add a smell to the Compendium, add its line here too.</b>
        /// <c>GeneralFixture</c> is intentionally absent: it is a standalone analyzer that the Compendium tests never load.
        /// </para>
        /// </remarks>
        /// <param name="diagnosticName">The diagnostic ID to keep enabled, e.g. <c>"MagicNumber"</c>.</param>
        public static (string filename, string content) EnableSingleDiagnosticForCompendium(string diagnosticName)
        {
            return
                (
                "/.editorconfig",
                $@"root = true
[*.cs]
dotnet_diagnostic.AssertionRoulette.severity = {Severity(diagnosticName, "AssertionRoulette")}
dotnet_diagnostic.ConditionalTest.severity = {Severity(diagnosticName, "ConditionalTest")}
dotnet_diagnostic.DuplicateAssert.severity = {Severity(diagnosticName, "DuplicateAssert")}
dotnet_diagnostic.EagerTest.severity = {Severity(diagnosticName, "EagerTest")}
dotnet_diagnostic.EmptyTest.severity = {Severity(diagnosticName, "EmptyTest")}
dotnet_diagnostic.ExceptionHandling.severity = {Severity(diagnosticName, "ExceptionHandling")}
dotnet_diagnostic.IgnoredTest.severity = {Severity(diagnosticName, "IgnoredTest")}
dotnet_diagnostic.MagicNumber.severity = {Severity(diagnosticName, "MagicNumber")}
dotnet_diagnostic.MysteryGuest.severity = {Severity(diagnosticName, "MysteryGuest")}
dotnet_diagnostic.RedundantAssertion.severity = {Severity(diagnosticName, "RedundantAssertion")}
dotnet_diagnostic.SleepyTest.severity = {Severity(diagnosticName, "SleepyTest")}
dotnet_diagnostic.UnknownTest.severity = {Severity(diagnosticName, "UnknownTest")}
dotnet_diagnostic.ObviousFail.severity = {Severity(diagnosticName, "ObviousFail")}


"
                );
        }

        private static string Severity(string name1, string name2)
        {
            return name1 == name2 ? "warning" : "none";
        }


    }
}
