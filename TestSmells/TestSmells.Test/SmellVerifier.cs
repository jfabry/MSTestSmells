using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using TestSmells.Compendium;

namespace TestSmells.Test
{
    /// <summary>
    /// A range of source text in a test's input, as the Roslyn testing framework expects it:
    /// lines and columns are <b>1-based</b> and the end position is <b>exclusive</b> (it points just after the last character).
    /// Create one with <see cref="SmellVerifier.At"/>.
    /// </summary>
    /// <remarks>
    /// Example: in <c>        public void TestMethod1()</c> (8 leading spaces) the name <c>TestMethod1</c> starts in column 21 and has
    /// 11 characters, so it is <c>At(line, 21, line, 32)</c>.
    /// </remarks>
    /// <param name="StartLine">First line of the range (1-based).</param>
    /// <param name="StartColumn">Column of the first character of the range (1-based).</param>
    /// <param name="EndLine">Last line of the range (1-based).</param>
    /// <param name="EndColumn">Column just after the last character of the range (1-based, exclusive).</param>
    internal readonly record struct SourceSpan(int StartLine, int StartColumn, int EndLine, int EndColumn);

    /// <summary>
    /// The entry point the smell tests use to run the analyzers over a piece of C# source and check which diagnostics come out.
    /// A typical test reads:
    /// <code>
    /// [TestMethod]
    /// public Task SimpleSleepyTest() =>
    ///     VerifyAsync(Smell, Source("SimpleSleepyTest.cs"),
    ///         Diag(Smell, At(16, 13, 16, 31), "TestMethod1"));
    /// </code>
    /// </summary>
    internal static class SmellVerifier
    {
        private static readonly ReferenceAssemblies Assemblies = TestSmellReferenceAssembly.Assemblies();

        // The Compendium's rules, by smell ID. Expected diagnostics are built from the rule itself (as the framework's own
        // Diagnostic(id) does), which makes the framework compare the formatted message text, and makes a mistyped smell ID fail fast.
        private static readonly Dictionary<string, DiagnosticDescriptor> Descriptors =
            new AnalyzerCompendium().SupportedDiagnostics.ToDictionary(descriptor => descriptor.Id);

        /// <summary>
        /// Builds a <see cref="SourceSpan"/>: the range of the test's source text that a diagnostic is expected to point at.
        /// Lines and columns are 1-based; the end column is exclusive (the column just after the last character).
        /// </summary>
        /// <param name="startLine">First line of the range (1-based).</param>
        /// <param name="startColumn">Column of the first character of the range (1-based).</param>
        /// <param name="endLine">Last line of the range (1-based). Equal to <paramref name="startLine"/> for a range inside one line.</param>
        /// <param name="endColumn">Column just after the last character of the range (1-based, exclusive).</param>
        /// <example>
        /// For <c>        Assert.IsTrue(false);</c> (8 leading spaces), the call <c>Assert.IsTrue(false)</c> is <c>At(14, 9, 14, 29)</c>
        /// when it is on line 14: it starts in column 9, has 20 characters, and the semicolon is not part of it.
        /// </example>
        public static SourceSpan At(int startLine, int startColumn, int endLine, int endColumn)
            => new(startLine, startColumn, endLine, endColumn);

        /// <summary>
        /// Describes one diagnostic that the smell is expected to report: its location (the squiggle) and the values filled into its message.
        /// </summary>
        /// <param name="smell">
        /// The smell's diagnostic ID, which is the smell's name (for example <c>"EagerTest"</c>). The tests keep it in a <c>Smell</c> constant.
        /// </param>
        /// <param name="location">
        /// The <b>primary location</b>: the text the squiggle underlines, built with <see cref="At"/>.
        /// What it covers depends on the smell (an assertion call, a method name, a whole statement, ...). For diagnostics that also carry additional locations, chain
        /// <see cref="WithAdditionalLocation"/>.
        /// </param>
        /// <param name="messageArguments">
        /// The values substituted into the message's <c>{0}</c>, <c>{1}</c>, ... placeholders, in order. The message template is the
        /// <c>AnalyzerMessageFormat</c> entry in the smell's <c>Resources.resx</c>.
        /// The test compares the resulting message text, so an argument that the template does not use is not checked.
        /// </param>
        /// <returns>The expected diagnostic, to be passed to one of the <c>Verify...</c> methods.</returns>
        public static DiagnosticResult Diag(string smell, SourceSpan location, params string[] messageArguments)
        {
            if (!Descriptors.TryGetValue(smell, out var descriptor))
            {
                throw new ArgumentException($"'{smell}' is not a smell of the AnalyzerCompendium. Known: {string.Join(", ", Descriptors.Keys)}", nameof(smell));
            }

            return new DiagnosticResult(descriptor)
                .WithSpan(location.StartLine, location.StartColumn, location.EndLine, location.EndColumn)
                .WithArguments(messageArguments);
        }

        /// <summary>
        /// Adds an <b>additional location</b> to an expected diagnostic (an entry of <c>Diagnostic.AdditionalLocations</c>).
        /// The analyzers use these to point at related code, for example the assertions behind an EagerTest or DuplicateAssert diagnostic.
        /// </summary>
        /// <param name="diagnostic">The expected diagnostic, as returned by <see cref="Diag"/>.</param>
        /// <param name="location">The additional location, built with <see cref="At"/>.</param>
        /// <returns>The expected diagnostic with the location appended.</returns>
        /// <remarks>
        /// Order matters: the locations are compared by position in the list, in the order of the calls. A diagnostic that has additional locations
        /// fails the test unless <b>all</b> of them are listed.
        /// </remarks>
        public static DiagnosticResult WithAdditionalLocation(this DiagnosticResult diagnostic, SourceSpan location)
            => diagnostic.WithSpan(location.StartLine, location.StartColumn, location.EndLine, location.EndColumn);

        /// <summary>
        /// Checks that running the <see cref="AnalyzerCompendium"/> with only <paramref name="smell"/> enabled on <paramref name="source"/>
        /// reports exactly the <paramref name="expected"/> diagnostics (none, if none are given).
        /// </summary>
        /// <param name="smell">The smell under test (its diagnostic ID). All other Compendium smells are switched off.</param>
        /// <param name="source">The C# source to analyze, usually read from the smell's folder in the corpus project with <see cref="Corpus.Read"/>.</param>
        /// <param name="expected">The diagnostics that must be reported, built with <see cref="Diag"/>. Leave empty when nothing must be reported.</param>
        public static Task VerifyAsync(string smell, string source, params DiagnosticResult[] expected)
            => RunAnalyzerAsync(source, TestOptions.EnableSingleDiagnosticForCompendium(smell), expected);

        /// <summary>
        /// Like <see cref="VerifyAsync"/>, but with extra <c>.editorconfig</c> settings, for testing options such as
        /// <c>dotnet_diagnostic.MysteryGuest.IgnoredFiles</c>.
        /// </summary>
        /// <param name="smell">The smell under test (its diagnostic ID). All other Compendium smells are switched off.</param>
        /// <param name="source">The C# source to analyze.</param>
        /// <param name="editorConfigLines">
        /// One or more <c>key = value</c> lines appended to the generated <c>.editorconfig</c> (inside its <c>[*.cs]</c> section),
        /// e.g. <c>"dotnet_diagnostic.UnknownTest.CustomAssertions = MyAssert"</c>.
        /// </param>
        /// <param name="expected">The diagnostics that must be reported, built with <see cref="Diag"/>. Leave empty when nothing must be reported.</param>
        public static Task VerifyWithOptionsAsync(string smell, string source, string editorConfigLines, params DiagnosticResult[] expected)
        {
            var (filename, content) = TestOptions.EnableSingleDiagnosticForCompendium(smell);
            return RunAnalyzerAsync(source, (filename, content + editorConfigLines + "\n"), expected);
        }

        /// <summary>
        /// Like <see cref="VerifyAsync"/>, but one assembly is left out of the references, to test a compilation that lacks some symbol
        /// (for instance <c>System.Threading.Thread</c>, which is defined in <c>System.Threading.Thread.dll</c>). The source must not
        /// need that assembly. Throws if no reference has that name, so a mistyped name does not make the test pass for nothing.
        /// </summary>
        /// <param name="smell">The smell under test (its diagnostic ID). All other Compendium smells are switched off.</param>
        /// <param name="source">The C# source to analyze.</param>
        /// <param name="assemblyName">The file name of the reference to leave out, without extension.</param>
        /// <param name="expected">The diagnostics that must be reported, built with <see cref="Diag"/>. Leave empty when nothing must be reported.</param>
        public static Task VerifyWithoutAssemblyAsync(string smell, string source, string assemblyName, params DiagnosticResult[] expected)
            => RunAnalyzerAsync(source, TestOptions.EnableSingleDiagnosticForCompendium(smell), expected, assemblyName);

        /// <summary>
        /// Like <see cref="VerifyAsync"/>, but with a second project that the project of <paramref name="source"/> references, as one
        /// project of a solution references another: the analyzer sees the types of <paramref name="librarySource"/>, but its code is
        /// not part of the compilation that is analyzed.
        /// </summary>
        public static Task VerifyWithLibraryAsync(string smell, string source, string librarySource, params DiagnosticResult[] expected)
            => RunAnalyzerAsync(source, TestOptions.EnableSingleDiagnosticForCompendium(smell), expected, librarySource: librarySource);

        /// <summary>
        /// Checks a code fix: the smell must be reported on <paramref name="source"/> exactly as <paramref name="expected"/> says, and
        /// applying the fix must turn <paramref name="source"/> into <paramref name="fixedSource"/>.
        /// </summary>
        /// <typeparam name="TCodeFix">The code fix provider under test.</typeparam>
        /// <param name="smell">The smell under test (its diagnostic ID). All other Compendium smells are switched off.</param>
        /// <param name="source">The C# source that contains the smell.</param>
        /// <param name="fixedSource">The C# source expected after the fix, usually the matching <c>...Fixed.cs</c> corpus file.</param>
        /// <param name="expected">The diagnostics reported on <paramref name="source"/>, built with <see cref="Diag"/>.</param>
        /// <remarks>
        /// The testing framework also checks the provider's "fix all" behaviour (document, project and solution scope), and that no diagnostic
        /// is left after the fix.
        /// </remarks>
        public static async Task VerifyFixAsync<TCodeFix>(string smell, string source, string fixedSource, params DiagnosticResult[] expected)
            where TCodeFix : CodeFixProvider, new()
        {
            var test = new CSharpCodeFixTest<AnalyzerCompendium, TCodeFix, DefaultVerifier>
            {
                TestCode = source,
                FixedCode = fixedSource,
                ReferenceAssemblies = Assemblies,
            };
            test.TestState.AnalyzerConfigFiles.Add(TestOptions.EnableSingleDiagnosticForCompendium(smell));
            test.ExpectedDiagnostics.AddRange(expected);
            await test.RunAsync();
        }

        /// <summary>
        /// Smoke test: runs <typeparamref name="TAnalyzer"/> with <b>all</b> of its rules enabled on an empty source file, with the default
        /// reference assemblies (so without MSTest), and checks that it reports nothing and does not crash.
        /// </summary>
        /// <typeparam name="TAnalyzer">The analyzer to run.</typeparam>
        /// <remarks>
        /// The analyzers stop early when MSTest is not referenced, so this only exercises that early exit, not any smell logic.
        /// </remarks>
        public static Task VerifyEmptyProgramAsync<TAnalyzer>()
            where TAnalyzer : DiagnosticAnalyzer, new()
            => new CSharpAnalyzerTest<TAnalyzer, DefaultVerifier> { TestCode = "" }.RunAsync();

        private static async Task RunAnalyzerAsync(string source, (string filename, string content) editorConfig, DiagnosticResult[] expected,
            string leftOutAssembly = null, string librarySource = null)
        {
            var test = new CSharpAnalyzerTest<AnalyzerCompendium, DefaultVerifier>
            {
                TestCode = source,
                ReferenceAssemblies = Assemblies,
            };
            if (leftOutAssembly != null)
            {
                test.SolutionTransforms.Add((solution, projectId) =>
                {
                    var leftOut = solution.GetProject(projectId).MetadataReferences.OfType<PortableExecutableReference>()
                        .Where(reference => Path.GetFileNameWithoutExtension(reference.FilePath) == leftOutAssembly).ToList();
                    if (leftOut.Count == 0) { throw new InvalidOperationException($"No reference named {leftOutAssembly} to leave out."); }
                    foreach (var reference in leftOut) { solution = solution.RemoveMetadataReference(projectId, reference); }
                    return solution;
                });
            }
            if (librarySource != null)
            {
                test.TestState.AdditionalProjects["Library"].Sources.Add(librarySource);
                test.TestState.AdditionalProjectReferences.Add("Library");
            }
            test.TestState.AnalyzerConfigFiles.Add(editorConfig);
            test.ExpectedDiagnostics.AddRange(expected);
            await test.RunAsync();
        }
    }

    /// <summary>
    /// Access to the corpus: the C# files, one folder per smell, that the tests feed to the analyzers.
    /// They live in two projects that are siblings of this one, and are test input, not code: those projects do not compile them.
    /// TestSmells.TestCorpus has the inputs the analyzer tests use (a code fix test reads its input from there too, when an analyzer test
    /// also uses it); TestSmells.TestFixesCorpus has the files only the code fix tests use (the <c>...Fixed.cs</c> expected results and
    /// the inputs no analyzer test reads).
    /// </summary>
    internal static class Corpus
    {
        private static readonly string CorpusDirectory = FindProjectDirectory("TestSmells.TestCorpus");
        private static readonly string FixesCorpusDirectory = FindProjectDirectory("TestSmells.TestFixesCorpus");

        /// <summary>Reads a file of the analyzer corpus (TestSmells.TestCorpus) as text.</summary>
        /// <param name="smell">The smell's folder name in the corpus project, e.g. <c>"EagerTest"</c>.</param>
        /// <param name="pathInCorpus">The path inside that smell's folder, one part per folder, ending with the file name.</param>
        /// <returns>The file's text.</returns>
        /// <example>
        /// <c>Corpus.Read("MysteryGuest", "FileRead", "ReadAllText.cs")</c> reads <c>TestSmells.TestCorpus/MysteryGuest/FileRead/ReadAllText.cs</c>.
        /// </example>
        public static string Read(string smell, params string[] pathInCorpus)
            => ReadExact(CorpusDirectory, smell, pathInCorpus);

        /// <summary>Reads a file of the code fix corpus (TestSmells.TestFixesCorpus) as text.</summary>
        /// <param name="smell">The smell's folder name in the fixes corpus project, e.g. <c>"EagerTest"</c>.</param>
        /// <param name="pathInCorpus">The path inside that smell's folder, one part per folder, ending with the file name.</param>
        /// <returns>The file's text.</returns>
        /// <example>
        /// <c>Corpus.ReadFix("EmptyTest", "EmptytestFixed.cs")</c> reads <c>TestSmells.TestFixesCorpus/EmptyTest/EmptytestFixed.cs</c>.
        /// </example>
        public static string ReadFix(string smell, params string[] pathInCorpus)
            => ReadExact(FixesCorpusDirectory, smell, pathInCorpus);

        // Reads the file, but only when every part of its path is spelled as it is on disk: the file system of Windows (and of macOS) does not tell
        // "Cleantest.cs" from "CleanTest.cs", so a test with the wrong case would pass here and fail on Linux, or the other way round.
        private static string ReadExact(string corpusDirectory, string smell, string[] pathInCorpus)
        {
            var directory = corpusDirectory;
            foreach (var part in new[] { smell }.Concat(pathInCorpus))
            {
                var next = Path.Combine(directory, part);
                var spelledLikeThat = Directory.Exists(directory)
                    && Directory.EnumerateFileSystemEntries(directory).Any(entry => string.Equals(Path.GetFileName(entry), part, StringComparison.Ordinal));
                if (!spelledLikeThat && (File.Exists(next) || Directory.Exists(next)))
                {
                    throw new FileNotFoundException("The corpus path \"" + next + "\" differs in case from the one on disk: no file or folder is called \"" + part + "\" in \"" + directory + "\".");
                }
                directory = next;
            }

            return File.ReadAllText(directory);
        }

        // Walks up from the build output until a folder has the project as a child (this project's parent folder).
        private static string FindProjectDirectory(string project)
        {
            for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
            {
                var candidate = Path.Combine(directory.FullName, project);
                if (File.Exists(Path.Combine(candidate, project + ".csproj")))
                {
                    return candidate;
                }
            }

            throw new InvalidOperationException("Could not find the " + project + " project above " + AppContext.BaseDirectory);
        }
    }
}
