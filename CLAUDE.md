# CLAUDE.md

Guidance for working in this repository.

## What this is

**MSTestSmells** — Roslyn analyzers and code fixes that detect (and in some cases auto-fix) *test smells* in
C# projects that use **MSTest** (`Microsoft.VisualStudio.TestTools.UnitTesting`). It ships in three forms:

1. **In-editor analyzers/code fixes** – NuGet analyzer package (`TestSmells.Package`) and a VSIX (`TestSmells.Vsix`).
2. **Command-line tool** (`TestSmells.Console`) – loads a whole `.sln` via MSBuildWorkspace, runs the analyzers
   and writes CSV reports.
3. A unit-test project (`TestSmells.Test`) that exercises everything with the Roslyn analyzer-testing framework.

`README.md` documents the user-facing smells, `.editorconfig` settings and CLI flags — keep it in sync when you
add or change a smell, a fix or a CLI option.

## Solution layout

`TestSmells.sln` (Visual Studio 17). Note the console project lives at the repo root, the rest under `TestSmells/`.

| Project | TFM | Role |
|---|---|---|
| `TestSmells/TestSmells` | netstandard2.0 | **Analyzers.** Roslyn 4.7, `EnforceExtendedAnalyzerRules=true`. |
| `TestSmells/TestSmells.CodeFixes` | netstandard2.0 | **Code fix providers.** References the analyzer project (uses each analyzer's `DiagnosticId`). `RootNamespace` is `TestSmells`. |
| `TestSmells/TestSmells.Test` | netcoreapp3.1 | MSTest 3.1.1 + `Microsoft.CodeAnalysis.*.Testing.MSTest`. |
| `TestSmells/TestSmells.Package` | netstandard2.0 | Packs both DLLs into `analyzers/dotnet/cs` (`GeneratePackageOnBuild`, id `TestSmells`, v1.0.1.0). |
| `TestSmells/TestSmells.Vsix` | net472 | VSIX wrapper; needs Visual Studio + VSSDK to build. |
| `TestSmells.Console` | net7.0 | CLI (`CommandLineParser`, `Microsoft.Build.Locator`, `Workspaces.MSBuild`). References analyzer project only. |

### Analyzer project (`TestSmells/TestSmells`)

- `Compendium/AnalyzerCompendium.cs` — the **single registered `DiagnosticAnalyzer`** for 13 of the 14 smells.
  `CompilationStartAction` resolves the MSTest/`System` symbols (bails out if MSTest isn't referenced), then a
  `RegisterSymbolStartAction` over `SymbolKind.Method` filters to `[TestMethod]` methods inside `[TestClass]`
  classes and wires each smell. `IgnoredTest` is the exception: it is a plain `RegisterSymbolAction`.
- `Compendium/<Smell>/<Smell>Analyzer.cs` — **not** `DiagnosticAnalyzer` subclasses. Each is a static helper class with a
  `DiagnosticId` const, a `Rule` (`internal static`, category `"Test Smells"`, default severity Warning), and
  either `RegisterOperationActions`, `AnalyzeXxx(...)` factories returning `Action<…Context>`, or
  `RegisterTwoPartAnalysis` (collect invocations into a `ConcurrentBag` via an operation action, report in
  `RegisterSymbolEndAction` — used by AssertionRoulette, DuplicateAssert, UnknownTest, MysteryGuest).
  Each rule must also be added to `AnalyzerCompendium.ListOfDiagnostics()` or it won't be reportable.
- `Compendium/<Smell>/Resources.resx` (+ generated `Resources.Designer.cs`) — `AnalyzerTitle`,
  `AnalyzerMessageFormat`, `AnalyzerDescription`. Format-string args must match what `Diagnostic.Create` passes.
- `GeneralFixture/GeneralFixtureAnalyzer.cs` — the one smell that is a **standalone `[DiagnosticAnalyzer]`**
  (outside the Compendium, registered separately in the Console and tests). It works per `[TestClass]` using
  `[TestInitialize]` field assignments vs. field references in each test.
- `Utils.cs` (`TestUtils`) — shared helpers: `AssertionMethodNames` (Assert/CollectionAssert/StringAssert method names),
  `GetAssertionMethodSymbols`, `MethodIsInList`, `TestMethodInTestClass`, `AttributeIsInSymbol`, `GetBlockOperation`,
  `CollectAssertions`, and `MethodNameProperty`/`ImmProperty` helpers.
- `SettingSingleton.cs` — global settings override used by the CLI's JSON config
  (`SetSettings(dict, hardOverride)`); `GetSettings(options, key)` falls back to `.editorconfig`
  (`AnalyzerConfigOptions`) unless `hardOverride` is set. Used by `MysteryGuest` (`IgnoredFiles`) and
  `UnknownTest` (`CustomAssertions`). It is process-global mutable state — don't rely on it from the analyzers' tests.
- `_Replace/` — **template** for a new smell (`ReplaceAnalyzer`, `Resources`; its registration is commented out and the
  body throws `NotImplementedException`). Copy it when adding a smell; don't register it.
- `AnalyzerReleases.Unshipped.md` — release-tracking file. It currently lacks `RedundantAssertion` and `ObviousFail`
  (and lists `GeneralFixture` etc.); update it when adding rules.

### Smells and diagnostic IDs

`AssertionRoulette`, `ConditionalTest`, `DuplicateAssert`, `EagerTest`, `EmptyTest`, `ExceptionHandling`,
`GeneralFixture`, `IgnoredTest`, `MagicNumber`, `MysteryGuest`, `ObviousFail`, `RedundantAssertion`, `SleepyTest`,
`UnknownTest`. The diagnostic ID equals the smell name (no `XXXnnnn` numbering).

Every diagnostic carries a `"MethodName"` entry in `Diagnostic.Properties` (`TestUtils.MethodNameProperty`) — the CLI's
per-method summary depends on it, so keep adding it to new diagnostics.

### Code fixes (`TestSmells/TestSmells.CodeFixes`)

One folder per fixable smell: AssertionRoulette (add message arg), EagerTest (split into several tests),
EmptyTest (add `NotImplementedException`), IgnoredTest (remove `[Ignore]`), MagicNumber (extract local constant),
ObviousFail (replace with `Assert.Fail()`), RedundantAssertion (remove). Pattern: `[ExportCodeFixProvider]` class with
`FixableDiagnosticIds`, `BatchFixer`, and a `CodeFixResources.resx` holding `CodeFixTitle`. Namespaces are
`TestSmells.<Smell>` (not `TestSmells.CodeFixes.*`); the analyzer is imported via `TestSmells.Compendium.<Smell>`.
EagerTest locates things via `Diagnostic.AdditionalLocations` (index 0 = test method, rest = assertion invocations).
`_Replace/DefaultCodeFixProvider.cs` is the template and is incomplete on purpose.

The CodeFixes csproj has a stale `WindowsBase` `HintPath` (`..\..\..\..\Program Files (x86)\...`) — harmless on this machine, but don't "fix" things by copying it.

### Console tool (`TestSmells.Console`)

`Program.cs` flow: parse args → `MSBuildLocator.RegisterDefaults()` → open solution → compile every project →
run `new AnalyzerCompendium()` + `new GeneralFixtureAnalyzer()` via `compilation.WithAnalyzers(...)` →
filter by severity config (`AD0001` analyzer-exception diagnostics are printed in red and excluded) → print per-project
summary → CSV outputs. Projects that don't reference MSTest are reported as "Project has no tests".
CSV rows are tab-separated (`DiagnosticCSVFormatter`, `Printer`). Options (`ConsoleProgramOptions.cs`):
`-s/--solution` (required), `-o/--output`, `-m/--method_output`, `-l/--method_list_output`, `-c/--config`,
`-i/--ignore_default_config`. Config JSON: free-form keys feed `SettingSingleton`; a `"severity"` object maps
smell ID → `error|warning|suggestion|silent`.

`TestSmells.Console/Properties/launchSettings.json` contains profiles pointing at the original author's machine
(`C:\Repos\TestSmellsMemoria`, `C:\Users\frano\...`); edit paths before using them.
`CountTests` / `Program.TestSmellAnalyzers()` must be kept in step with the analyzers if a new standalone analyzer is added.

## Build & test

Needs the .NET SDK (any recent SDK builds it; this machine has SDK 10.x only). The VSIX project needs Visual Studio.

```bash
dotnet build TestSmells/TestSmells.Test/TestSmells.Test.csproj     # analyzers + code fixes + tests (verified: 0 errors)
dotnet build TestSmells.Console/TestSmells.Console.csproj          # CLI (verified: 0 errors)
dotnet test  TestSmells/TestSmells.Test/TestSmells.Test.csproj     # see runtime note below
dotnet test  TestSmells/TestSmells.Test/TestSmells.Test.csproj --filter "FullyQualifiedName~EagerTest"
dotnet run --project TestSmells.Console -- -s <path\to\solution.sln> -o out.csv -m methods.csv
```

**Runtime gotcha:** the test project targets `netcoreapp3.1`, and only newer runtimes are installed here, so
`dotnet test` fails to start unless you roll forward:

```bash
DOTNET_ROLL_FORWARD=Major dotnet test TestSmells/TestSmells.Test/TestSmells.Test.csproj
```

With that, the full suite (287 tests) passed in ~33 s. Build emits ~40 harmless `MSB3277`/netcoreapp3.1 warnings. The
tests download the `Net70` reference assemblies and `MSTest.TestFramework 3.1.1` via NuGet on first run
(see `TestSmellReferenceAssembly.cs`), so they need network access initially. `NuGet.Config` only adds the
`dotnet-tools` feed (the default nuget.org source still applies).

## Test architecture (`TestSmells.Test`)

- One folder per smell: `<Smell>UnitTests.cs` (analyzer), optionally `<Smell>CodefixUnitTests.cs`, plus a `Corpus/`
  directory of real `.cs` input files. `AssertionRoulette` and `MagicNumber` are split into several test classes
  and have large generated-looking corpora (`Corpus/<Assert|CollectionAssert|StringAssert>/<Method>/{MessageBoth,NoMessageBoth}.cs`,
  `Corpus/AreEqual/<TypeA><TypeB>[L].cs`).
- **Corpus files are excluded from compilation** via `Compile/EmbeddedResource/None Remove="<Smell>\Corpus\**"` entries in
  `TestSmells.Test.csproj`. A **new smell folder needs those three entries** or its corpus will be compiled into the test assembly.
- `TestReader` (namespace `TestReading`) reads corpus files at runtime relative to the *project directory*, computed as
  three levels above `Environment.CurrentDirectory` (`bin/Debug/<tfm>`). Usage: `new TestReader("EagerTest", "Corpus").ReadTest("Foo.cs")`.
  Fixed-code expectations use a sibling `FooFixed.cs`.
- Typical analyzer test: `VerifyCS = CSharpAnalyzerVerifier<AnalyzerCompendium>`; build a `VerifyCS.Test` with
  `TestCode`, `ExpectedDiagnostics` (`VerifyCS.Diagnostic("EagerTest").WithSpan(...).WithArguments(...)` — extra `WithSpan` calls
  are the diagnostic's additional locations), `ReferenceAssemblies = TestSmellReferenceAssembly.Assemblies()` (Net70 + MSTest
  3.1.1), then `test.TestState.AnalyzerConfigFiles.Add(TestOptions.EnableSingleDiagnosticForCompendium("<Smell>"))` so
  only the smell under test is on (all other Compendium IDs set to `none`).
  When you add a smell, add it to `TestOptions.EnableSingleDiagnosticForCompendium`. (`EagerTest` is currently *not* in that
  list, so it stays enabled in every other smell's tests.)
  Line/column spans in expectations are tied to corpus file layout — editing a corpus file shifts them.
- Code-fix tests use `CSharpCodeFixVerifier<Analyzer, CodeFixProvider>` and `FixedCode`.
- `Verifiers/` contains the stock Roslyn analyzer-template verifier boilerplate (C# and VB variants; the VB ones are unused).
- `TestSmells.Test.csproj` and `.editorconfig` contain stale absolute paths to `C:\Repos\TestSmellsMemoria\...`; they are harmless but not portable.
  `TestSmells.Test/.editorconfig` silences `UnknownTest` for the test project itself.

## Adding a new smell (checklist)

1. Copy `TestSmells/TestSmells/_Replace` → `Compendium/<Smell>/`; rename the class, set `DiagnosticId`, fill `Resources.resx` (+ `.Designer.cs`
   and the `<Compile Update>`/`<EmbeddedResource Update>` entries in `TestSmells.csproj`).
2. Expose `internal static DiagnosticDescriptor Rule` and the registration/analysis method; add the rule to `ListOfDiagnostics()` and register it in
   `AnalyzerCompendium` inside the test-method symbol-start action.
3. Add the diagnostic ID to `AnalyzerReleases.Unshipped.md`.
4. Optional fix: add `<Smell>/…CodeFixProvider.cs` + `CodeFixResources.resx` in `TestSmells.CodeFixes` (and csproj entries).
5. Tests: `TestSmells.Test/<Smell>/…UnitTests.cs`, `Corpus/`, csproj `Remove` entries, and `TestOptions.EnableSingleDiagnosticForCompendium`.
6. Update `README.md` tables.

## Conventions & gotchas

- Smell logic is built on **`IOperation`** trees (`OperationKind.Invocation`, `MethodBody`, etc.) plus attribute/`IMethodSymbol` matching by
  `SymbolEqualityComparer`; assertions are recognized by *symbol* against `Assert`, `StringAssert`, `CollectionAssert`
  (`TestUtils.AssertionMethodNames`), not by name text (except `UnknownTest`, which also treats any method whose name contains "assert" as an assertion).
- Analyzers must run concurrently and must not throw (`AD0001` in the CLI means an analyzer crashed). Use `ConcurrentBag`/`ConcurrentDictionary` for state shared across actions.
- `EagerTest` deliberately ignores methods in the `System` namespace (recent commit "Eager Test ignores System Methods").
- Generated code is not analyzed (`GeneratedCodeAnalysisFlags.None`).
- Many source files start with a UTF-8 BOM; preserve a file's existing BOM/line endings when editing.
- `.Designer.cs` files are auto-generated by `ResXFileCodeGenerator`; edit the `.resx` and keep the Designer in step manually if not building in Visual Studio.
- Git: default branch `master`; history is short, informal commit messages.
