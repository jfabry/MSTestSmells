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
| `TestSmells/TestSmells` | netstandard2.0 | **Analyzers.** Roslyn **5.6.0** (+ `Microsoft.CodeAnalysis.Analyzers` 5.3.0, the minimum Roslyn 5.6 requires), `EnforceExtendedAnalyzerRules=true`. |
| `TestSmells/TestSmells.CodeFixes` | netstandard2.0 | **Code fix providers.** References the analyzer project (uses each analyzer's `DiagnosticId`). `RootNamespace` is `TestSmells`. |
| `TestSmells/TestSmells.Test` | net10.0 | MSTest 3.1.1 + `Microsoft.CodeAnalysis.CSharp.{Analyzer,CodeFix}.Testing` 1.1.4 (the `.MSTest` variants are deprecated). |
| `TestSmells/TestSmells.TestCorpus` | net10.0 | The C# input files ("corpus") the analyzer tests use, one folder per smell. **Compiled, and it has the MSTest adapter, so Test Explorer / `dotnet test` find its 545 tests, which are not meant to pass** (158 fail, see Test architecture). |
| `TestSmells/TestSmells.TestFixesCorpus` | net10.0 | Same idea for what only the code fix tests use: the `...Fixed.cs` expected results and the inputs no analyzer test reads. **Not compiled** (they are listed as `None` items so they show up in Solution Explorer): an input and its `...Fixed.cs` share class names. |
| `TestSmells/TestSmells.Package` | netstandard2.0 | Packs both DLLs into `analyzers/dotnet/cs` (`GeneratePackageOnBuild`, id `TestSmells`, v2.0.0). |
| `TestSmells/TestSmells.Vsix` | net472 | VSIX wrapper, targets Visual Studio **18.12+** (amd64, `[18.12,19.0)`); built with Visual Studio's MSBuild, not `dotnet build` (see Build & test). |
| `TestSmells.Console` | net10.0 | CLI (`CommandLineParser`, `Microsoft.Build.Locator`, `Workspaces.MSBuild`). References analyzer project only. |

### Analyzer project (`TestSmells/TestSmells`)

- `Compendium/AnalyzerCompendium.cs` — the **single registered `DiagnosticAnalyzer`** for all 14 smells.
  `CompilationStartAction` resolves the MSTest/`System` symbols (bails out if MSTest isn't referenced; a missing `IgnoreAttribute` only
  leaves out `IgnoredTest`, and a missing `Thread` or `Task` only the `Thread.Sleep` or `Task.Delay` of `SleepyTest`: both are looked up with `GetTypesByMetadataName`, because
  `GetTypeByMetadataName` gives null when two references define the type), then a
  `RegisterSymbolStartAction` over `SymbolKind.Method` filters to the test methods (`TestMethodFinder`, see below)
  and wires each smell. Two smells are the exception: `IgnoredTest` is a plain `RegisterSymbolAction`, and
  `GeneralFixture` works per test class (see below).
- `Compendium/<Smell>/<Smell>Analyzer.cs` — **not** `DiagnosticAnalyzer` subclasses. Each is a static helper class with a
  `DiagnosticId` const, a `Rule` (`internal static`, category `"Test Smells"`, default severity Warning), and
  either `RegisterOperationActions`, `AnalyzeXxx(...)` factories returning `Action<…Context>`, or
  `RegisterTwoPartAnalysis` (collect invocations into a `ConcurrentBag` via an operation action, report in
  `RegisterSymbolEndAction` — used by AssertionRoulette, DuplicateAssert, UnknownTest). MysteryGuest looks at the whole method at once instead, with one `RegisterOperationBlockAction`.
  Each rule must also be added to `AnalyzerCompendium.ListOfDiagnostics()` or it won't be reportable.
- `Compendium/<Smell>/Resources.resx` (+ generated `Resources.Designer.cs`) — `AnalyzerTitle`,
  `AnalyzerMessageFormat`, `AnalyzerDescription`. Format-string args must match what `Diagnostic.Create` passes.
- `Compendium/GeneralFixture/GeneralFixtureAnalyzer.cs` — the one smell that works per `[TestClass]` instead of per test method:
  `RegisterClassAnalysis` (called from `CompilationAction`, right after the `TestClass`/`TestMethod` lookups, so it doesn't depend on
  the other symbols) registers a plain `RegisterSymbolAction` over `SymbolKind.NamedType` (it used to be a symbol-start/end pair with operation actions).
  For a `[TestClass]` that is not `[Ignore]`d (nor has an `[Ignore]`d base class) it finds the **setup methods** of the class **and of its base classes that are in this compilation** (the constructor without parameters, the `[TestInitialize]` methods and the `[ClassInitialize]` methods, of a base class only with
  `InheritanceBehavior.BeforeEachDerivedClass`; field initializers are not setup: the maintainer's choice, CR-14), the assignments they make to the
  **fixture members** (fields and auto-properties of the class and its bases, except those of MSTest's `TestContext` type: keeping the context is not setup, also CR-14), and reports, for each test declared in the class that is not `[Ignore]`d, the assignments to members that
  the test does not use, at the assignment (which can be in a helper, or in a base class in another file). The code of the other methods is read through
  `Compilation.GetSemanticModel(tree).GetOperation(syntax)` (`MethodFacts`, cached per compilation in a `ConcurrentDictionary`; RS1030 does not complain). Rules, each pinned in `GeneralFixtureUnitTests`:
  a test **uses** a member when it refers to it in its body (lambdas included) or in a method or property accessor of the class or a base class that it calls or refers to, transitively
  (an expression-bodied property too); `nameof(x)` is not a use; `_sut = new Sut(_mock)` makes a use of `_sut` a use of `_mock` (one way only, also when a helper makes the value; a local in
  between is not followed). **Setup** is an assignment of any kind in a setup method or in a method it calls (a local function that it calls too): `=`, `+=`, `??=`, `++`/`--`, a deconstruction, an
  `out`/`ref` argument (reported at the argument), a member of a struct field (reported for the struct field); not one in a lambda, and not in a local function that is not called. Methods of a class
  without source are not followed, nor are those of a base class in another project of the solution (`BaseClassInAnotherProject`). Limits: only the tests declared in the class are analyzed, not the ones it inherits; a method of another class is not followed, so a use of an internal or public member through it is not seen and the member is reported (`AUseThroughAMethodOfAnotherClassIsNotSeen`); a virtual helper that the class overrides is followed into the base declaration, not
  the override; and a diagnostic in a base class in another file may not show in the editor when only the derived file is analyzed (not checked). A constructor with parameters counts only when a setup method calls it (`: base(x)`); a parameterless constructor of a base class counts also when the
  derived class calls another one of it. It resolves `TestInitializeAttribute` itself and
  just skips the smell if it is missing (a missing `IgnoreAttribute` only means that no test is left out as ignored, a missing `ClassInitializeAttribute` that there are none to look at).
- `Utils.cs` (`TestUtils`) — shared helpers: `AssertionMethodNames` (Assert/CollectionAssert/StringAssert method names),
  `GetAssertionMethodSymbols`, `MethodIsInList`, `AttributeIsInSymbol`, `GetBlockOperation`,
  `CollectAssertions`, `GetOptionsOfFile`, `EnclosingActionInvocations` (the calls, such as `Assert.ThrowsException`, that have an operation inside a lambda argument; used by ExceptionHandling and MysteryGuest) and `ConstantValueThroughConversions` (the constant of a value, looking through the conversions without a user-defined operator: `(bool?)false`; ObviousFail and RedundantAssertion), `ComparedArgumentsAreTheSameValue` (the two compared arguments of an assertion are the same expression, by `OperationKey`, and `IsSideEffectFree`, and for the `delta` overloads a constant delta that is not negative and no NaN value: `DeltaLeavesNoDoubt`; RedundantAssertion uses it for the assertions that then pass and ObviousFail for the ones that then fail), `IsBoxedValue` and `IsReferenceOrNull` (a value of a value type passed as `object` is a new box for each argument, so `AreSame` of it fails and `AreNotSame` passes; a reference gives the opposite; a `Nullable` and an unconstrained type parameter are neither; ObviousFail and RedundantAssertion), `OneLine` (the text of a syntax node on one line, for a message argument: the CLI writes the message into a tab-separated row; ObviousFail and MagicNumber use it), `IsSystemMethod` (a method, or a type for a call bound at run time, declared in `System` or below, whichever assembly; EagerTest and UnknownTest) and `MethodNameProperty`/`ImmProperty` helpers. The assertion lists (`GetAssertionMethodSymbols` and each
  smell's `RelevantAssertions`) are `HashSet<IMethodSymbol>`s compared by symbol equality, and `MethodIsInList` has an overload for them: every invocation of
  a test is looked up in several of them, and the scan of a list of 160 symbols cost about 6 µs per call against 0.05 µs for the lookup (measured with a
  throwaway benchmark). Settings that are read from the options (`UnknownTest.CustomAssertions`, `MysteryGuest.IgnoredFiles`) go through `GetOptionsOfFile`,
  with one cache per test method, so they are read and split once per method and only when needed, not for every invocation or literal.
- `TestMethodFinder.cs` — decides which methods are test methods, for every smell and for `IgnoredTest` (one instance per compilation, made in
  `CompilationAction`). A test method has `[TestMethod]` (or a subclass such as `[DataTestMethod]`) applied to the method itself (an override does not
  inherit it, and MSTest does not run such an override either) and is declared in a class that is a `[TestClass]`, **or a base class of a `[TestClass]`
  of the same compilation** (MSTest runs the tests of a base class in each derived `[TestClass]`, whether or not the base has the attribute; verified with
  MSTest 3.1.1), **or abstract** (it can only be used through a subclass, so a shared base from another project is analyzed too). A concrete class with
  `[TestMethod]`s that nothing derives from is not analyzed (`EmptyTestNotTestClassNotReported`), because MSTest never runs it. The base-type set is built
  lazily, only when a `[TestMethod]`, `[TestInitialize]` or `[ClassInitialize]` turns up in a class that is neither. A diagnostic for an inherited test is on the method in the base class. `IsSetupMethod` finds the `[TestInitialize]` and `[ClassInitialize]` methods of a test class (same class rule); only MysteryGuest analyzes them.
  `GetTestClasses`/`GetTestMethods` list the `[TestClass]` classes and the test methods of the compilation's own source, nested classes included; the CLI
  counts and lists tests through them (`-l`, the "test classes"/"test methods" counts), so those agree with what is analyzed, except that they also count the types of generated code, which the analyzers skip (`TestMethodFinderUnitTests`).
- `HelperMethods.cs` — follows the **helpers of a test**: the methods with code of its class and of its base classes, transitively, in this compilation (not local functions, which are part of the method that declares them; not other classes, properties,
  constructors or a base class in another project). One instance per compilation, made in `CompilationAction`, reads the calls of each helper once; `Find` gives the first one that a smell is looking for. SleepyTest (a sleep) and UnknownTest (an assertion)
  use it. EagerTest and GeneralFixture have their own rules about helpers.
- `OperationKey.cs` — a text key for an `IOperation`, so that operations that mean the same get the same key and can be grouped with a dictionary instead of compared
  pairwise (`DuplicateAssert` uses it). A reference is keyed by the symbol it binds to (`Foo()` = `this.Foo()`, `Math.Abs` = `System.Math.Abs`, two locals with the same name in
  different scopes differ), an expression with a constant value is that value together with its type (`1`, `1L` and `1.0` differ), and whitespace, comments and parentheses do not matter. Only the operation kinds in `Append` are handled; any other
  (lambdas, `await`, interpolated strings, patterns, ...) is compared by its source tokens, so it can miss a duplicate but never invent one. An instance caches how it wrote each
  symbol: one per test method, not thread-safe. Used by DuplicateAssert, and by RedundantAssertion and ObviousFail through `TestUtils.ComparedArgumentsAreTheSameValue`.
- `SettingSingleton.cs` — global settings override used by the CLI's JSON config
  (`SetSettings(dict, hardOverride)`); `GetSettings(options, key)` falls back to `.editorconfig`
  (`AnalyzerConfigOptions`) unless `hardOverride` is set. Used by `MysteryGuest` (`IgnoredFiles`) and
  `UnknownTest` (`CustomAssertions`). The JSON keys are compared without regard to case, like the keys of an
  `.editorconfig` (`AnalyzerConfigOptions.KeyComparer`); a null dictionary means no settings. It is process-global state, replaced as a whole by
  `SetSettings` and created by a static initializer (thread-safe) — don't rely on it from the analyzers' tests. `SettingSingletonUnitTests` is the one
  test class that sets it, and each of its tests ends by putting back neutral settings (no values, no override).
- `_Replace/` — **template** for a new smell (`ReplaceAnalyzer`, `Resources`; its body throws `NotImplementedException`). It is kept in the repo
  but **excluded from compilation** (`<Compile Remove>`/`<EmbeddedResource Remove>` in the csproj), so it isn't shipped. Copy it into
  `Compendium/<Smell>/` when adding a smell (it compiles once it lives outside `_Replace`); don't register it.
- There are deliberately **no `AnalyzerReleases.Shipped.md` / `AnalyzerReleases.Unshipped.md`** files (release tracking was removed; they were
  already out of date), and the resulting `RS2008` ("enable analyzer release tracking") warning is suppressed via `<NoWarn>` in `TestSmells.csproj`.
  To bring release tracking back, restore the two files and remove that `NoWarn`.

### Smells and diagnostic IDs

`AssertionRoulette`, `ConditionalTest`, `DuplicateAssert`, `EagerTest`, `EmptyTest`, `ExceptionHandling`,
`GeneralFixture`, `IgnoredTest`, `MagicNumber`, `MysteryGuest`, `ObviousFail`, `RedundantAssertion`, `SleepyTest`,
`UnknownTest`. The diagnostic ID equals the smell name (no `XXXnnnn` numbering).

Every diagnostic carries a `"MethodName"` entry in `Diagnostic.Properties` (`TestUtils.MethodNameProperty`) — the CLI's
per-method summary depends on it, so keep adding it to new diagnostics.

### Code fixes (`TestSmells/TestSmells.CodeFixes`)

One folder per fixable smell: AssertionRoulette (add message arg, see Conventions), EagerTest (split into several tests, one per assertion and not one per method under test: the maintainer's choice, CR-10, so the README says that tests checking the same method may need merging),
EmptyTest (add `NotImplementedException`, first in the body), IgnoredTest (remove `[Ignore]`), MagicNumber (extract local constant),
ObviousFail (replace with `Assert.Fail()`, see its bullet below), RedundantAssertion (remove, see its bullet below). Pattern: `[ExportCodeFixProvider]` class with
`FixableDiagnosticIds`, `BatchFixer` (MagicNumber has its own "fix all", see its bullet), and a `CodeFixResources.resx` holding `CodeFixTitle`. Namespaces are
`TestSmells.<Smell>` (not `TestSmells.CodeFixes.*`); the analyzer is imported via `TestSmells.Compendium.<Smell>`.
EagerTest locates things via `Diagnostic.AdditionalLocations` (index 0 = test method, rest = assertion invocations).
`_Replace/DefaultCodeFixProvider.cs` is the template and is incomplete on purpose (also excluded from compilation, like the analyzer template).

The AssertionRoulette fix is the one fix tied to the Visual Studio host: after applying it, it selects the inserted `"TODO: message"` text in the active editor through `EnvDTE`/`Microsoft.VisualStudio.Shell` (hence those two package references — don't remove them). They are the **18.12.x (Visual Studio 2026) SDK packages** (`envdte`/`Shell.15.0` 18.12.1603): the project deliberately requires
VS 2026 **18.12+** for the in-editor experience, matching the version it is tested on. The assembly version is 18.0.0.0 across all 18.x packages, and NuGet's 18.x series
starts at 18.11 (no 18.7 etc.). The 18.12 versions have none of the vulnerable transitive dependencies (`MessagePack`, `Microsoft.IO.Redist`, `System.Text.Json`)
that the 17.7 versions pulled in (18.11 still dragged in a vulnerable `MessagePack` 2.5.302, so don't go below 18.12 without re-checking). The test project references `System.Security.Cryptography.Pkcs` with a floating version (`10.*`, 10.0.16 at the moment) to override a vulnerable
transitive 9.0.6 from the Roslyn testing packages. Likewise `TestSmells.CodeFixes` references `System.Text.Json` directly, with a floating version (`*`, so a restore takes the latest stable one: 11.0.1 at the moment; builds are therefore not reproducible for that package): the 10.0.10 that the 18.12 packages bring in got two advisories in December 2026 (GHSA-jhxf-6qff-p2jg, GHSA-mr7c-36pq-2g89, fixed in 10.0.16 and 11.0.1), and nothing of it is shipped (the NuGet package has no dependencies, the VSIX holds the two DLLs only). `dotnet list TestSmells.sln package --vulnerable --include-transitive` should report nothing. The DTE lookup is wrapped in a try/catch so the selection step is skipped when it fails (behaviour outside Visual Studio, e.g. in the CLI or tests, is not specifically verified).

### Console tool (`TestSmells.Console`)

`Program.cs` flow: parse args → `MSBuildLocator.RegisterDefaults()` → open solution → compile every project →
run `new AnalyzerCompendium()` via `compilation.WithAnalyzers(analyzers, project.AnalyzerOptions)` (each compilation keeps its project's analyzer options, which carry the `.editorconfig` settings `UnknownTest.CustomAssertions` and `MysteryGuest.IgnoredFiles`; severities live on the compilation) →
filter by severity config (`AD0001` analyzer-exception diagnostics are printed in red and excluded) → print per-project
summary → CSV outputs. Projects that don't reference MSTest are reported as "Project has no tests".
CSV rows are tab-separated (`DiagnosticCSVFormatter`, `Printer`). Options (`ConsoleProgramOptions.cs`):
`-s/--solution` (required), `-o/--output`, `-m/--method_output`, `-l/--method_list_output`, `-c/--config`,
`-i/--ignore_default_config` (ignore the project's `.editorconfig` settings: only the JSON config counts, defaults for the rest, also without `-c`).
Config JSON: free-form keys feed `SettingSingleton`; a `"severity"` object maps smell ID → `error|warning|suggestion|silent` (`hidden` is not accepted).
Keys, smell IDs and severity values are all matched without regard to case.

The console project uses the latest Roslyn 5 (**5.13** at the moment): `Microsoft.CodeAnalysis` and `Workspaces.MSBuild` both float (`5.*`, so they always resolve to the same version; a restore takes the newest, and builds are not reproducible for them), newer than the
**5.6.0** the analyzers compile against — intentional: analyzers must keep targeting the oldest compiler they should load in. Current Visual Studio (18.12) ships
Roslyn 5.12, but raising the analyzers to that would make NuGet users' older .NET SDKs skip them (SDK 10.0.303 = Roslyn 5.6, 10.0.404 = 5.9, 11.0.100 = 5.12), so the
reference was deliberately kept at 5.6.0 (an earlier VS 18.7 install shipped 5.7; there is no stable 5.7.0 on NuGet). The CLI, in contrast, needs a Roslyn that can
load projects from the installed .NET SDK. It also carries explicit `Microsoft.Build.Framework` and
`Microsoft.NET.StringTools` references (both `ExcludeAssets="runtime" PrivateAssets="all"`); `Microsoft.Build.Locator` fails the build
(`MSBL001`) without them, and their version must be at least what `Workspaces.MSBuild` requires (18.7.1 up to Roslyn 5.13, otherwise `NU1605`), so they stay pinned.
When a newer Roslyn needs a newer `Microsoft.Build.Framework` (the restore says `NU1605`), bump those two with it. Don't remove them.

`TestSmells.Console/Properties/launchSettings.json` has two portable profiles (the old author-specific ones were removed):
`Help Message` (first, so a plain `dotnet run` just prints help) and `Analyze this solution` (`-s TestSmells.sln`,
`workingDirectory: ".."`, results printed to the console). `dotnet run` ignores `workingDirectory` (and doesn't expand
`$(SolutionDir)`), so the second profile works with `dotnet run --launch-profile "Analyze this solution"` only when invoked from the
repo root; it relies on `workingDirectory` in Visual Studio (not tested here). In general, `dotnet run` with no arguments applies the first
`Project` profile — pass `--no-launch-profile` or explicit args after `--` to avoid that.
`CountTests` counts through `TestMethodFinder`, so it follows the analyzers' definition of a test on its own; `Program.TestSmellAnalyzers()` must be kept in step
with the analyzers if a new standalone analyzer is added.

## Build & test

Requires the **.NET 10 SDK** (the test and console projects target `net10.0`). The analyzer, code-fix and package
projects stay on `netstandard2.0` and the VSIX on `net472` — those must not be retargeted, because Visual Studio/Roslyn
loads analyzers into its own process.

**Minimum hosts.** The VSIX installs only into Visual Studio 18.12+ (policy, set via the manifest's install target). Independently, because the analyzers reference
Roslyn 5.6.0, they only load in a compiler at least that new, so NuGet-package users need a .NET SDK whose Roslyn is >= 5.6 (the 10.0.3xx band or newer). Verified: SDK 10.0.115 ships Roslyn 5.0.0 and reports `CS9057` ("analyzer references version 5.6.0.0 of the compiler, which is newer
than the currently running version") and skips the analyzers, while 10.0.301 (since uninstalled; 10.0.303 has the same Roslyn 5.6.0) and 10.0.404 load them. The same minimums are published in the
"Requirements" section of `README.md` (which also ships inside the NuGet package) — update both together if the Roslyn reference changes.

The VSIX needs Visual Studio's MSBuild:

```bash
"C:\Program Files\Microsoft Visual Studio\18\Professional\MSBuild\Current\Bin\amd64\MSBuild.exe" TestSmells/TestSmells.Vsix/TestSmells.Vsix.csproj -restore
```

Output: `TestSmells.Vsix/bin/Debug/net472/TestSmells.Vsix.vsix` (~150 KB: the manifest plus `TestSmells.dll` and `TestSmells.CodeFixes.dll` only).

Installing it into Visual Studio's **experimental instance** (root suffix `TestSmells`, the one F5 uses; instance id from `vswhere`, e.g. `804ff16d`) from the command line:

```bash
"C:\Program Files\Microsoft Visual Studio\18\Professional\Common7\IDE\VSIXInstaller.exe" /quiet /rootSuffix:TestSmells /instanceIds:<id> /logFile:<log> TestSmells/TestSmells.Vsix/bin/Debug/net472/TestSmells.Vsix.vsix
```

Verified (VS 18.12.1): the install succeeds (exit code 0) and the experimental instance gets version 2.0.0. **Prerequisite versions in the manifest are the individual component
versions, not the VS product version** (e.g. `CoreEditor` was 18.11.x on a VS 18.12.1 install, so `[18.12,)` was rejected with `MissingReferencesException`); the product-version
constraint belongs in `InstallationTarget`, which is why the prerequisites are `[18.0,)`. Manually verified by the maintainer in the experimental instance (VS 18.12.1): the analyzers report the smell warnings and the Assertion
Roulette "add message" fix works in the editor. That check is manual — nothing automated covers the in-editor behaviour. The fix was reworked after it (where the message goes, empty messages, named arguments: the unit tests cover those) and the selection of the inserted text was not looked at again in the editor.

The VSIX is deliberately trimmed to those two DLLs: `IncludeCopyLocalReferencesInVSIXContainer=false` and `IncludeOutputGroupsInVSIX="BuiltProjectOutputGroup"` on the
project references. Without them it also shipped ~5.8 MB of NuGet dependencies (Humanizer, PolyType, `Shell.Styles` and its localized resources, ...), all of which Visual
Studio already provides and none of which our DLLs reference. If a future change makes the code fixes depend on a library that VS does not provide, it has to be
added back explicitly.

```bash
dotnet build TestSmells/TestSmells.Test/TestSmells.Test.csproj     # analyzers + code fixes + tests (verified: 0 errors)
dotnet build TestSmells.Console/TestSmells.Console.csproj          # CLI (verified: 0 errors)
dotnet build TestSmells/TestSmells.TestCorpus/TestSmells.TestCorpus.csproj   # checks that every corpus file compiles (verified: 0 warnings, 0 errors); its tests are not meant to pass (158 of 545 fail on purpose; the ones touching a hard-coded path are ignored, see Test architecture)
dotnet test  TestSmells/TestSmells.Test/TestSmells.Test.csproj     # all 515 tests pass, ~25 s
dotnet test  TestSmells/TestSmells.Test/TestSmells.Test.csproj --filter "TestCategory!=KnownBug"   # leaves out the tests that document an unfixed bug (there are none at the moment, see Test architecture)
dotnet test  TestSmells/TestSmells.Test/TestSmells.Test.csproj --filter "FullyQualifiedName~EagerTest"
dotnet run --project TestSmells.Console -- -s <path\to\solution.sln> -o out.csv -m methods.csv
```

The tests download the .NET 10 reference pack (`ReferenceAssemblies.Net.Net100` from the testing package) and `MSTest.TestFramework 3.1.1`
via NuGet on first run (see `TestSmellReferenceAssembly.cs`), so they need network access initially; these are the *compilation targets for the
corpus code*, independent of the test project's own TFM. `NuGet.Config` only adds the `dotnet-tools` feed (the default
nuget.org source still applies).

## Test architecture (`TestSmells.Test`)

- One folder per smell in the test project: `<Smell>UnitTests.cs` (analyzer), optionally `<Smell>CodefixUnitTests.cs`. The real `.cs` input files
  ("corpus") are **not** in this project but in two sibling projects, each with a folder of the same name per smell: `TestSmells/TestSmells.TestCorpus`
  (`TestSmells.TestCorpus/<Smell>/...`, the inputs the analyzer tests use) and `TestSmells/TestSmells.TestFixesCorpus` (`TestSmells.TestFixesCorpus/<Smell>/...`: the files only
  code fix tests read, i.e. the `...Fixed.cs` expected results and the inputs no analyzer test uses). A code fix test reads its input from wherever it lives: an input that an
  analyzer test also reads (e.g. `EmptyTest/Emptytest.cs`) stays in `TestCorpus`, its `Emptytest` fix test reads the expected result from `TestFixesCorpus`.
  `AssertionRoulette` and `MagicNumber` are split into several test classes
  and have large generated-looking corpora (`AssertionRoulette/<Assert|CollectionAssert|StringAssert>/<Method>/{MessageBoth,NoMessageBoth}.cs`, plus the special cases in `Assert/EdgeCases`,
  `Assert/EmptyMessage`, `Assert/NamedArguments` and `StringAssert/ComparisonType`;
  `MagicNumber/AreEqual/<TypeA><TypeB>[L].cs`).
- **The corpus files are test input, not code.** `TestSmells.TestCorpus` does compile (`dotnet build TestSmells/TestSmells.TestCorpus/TestSmells.TestCorpus.csproj`, 0 warnings),
  so the compiler checks the files: it references `Microsoft.NET.Test.Sdk` 18.12.0, `MSTest.TestAdapter` and `MSTest.TestFramework` 3.1.1 (same versions as `TestSmells.Test`; 3.1.1 is
  also what the tests compile the corpus against, keep them in step). **Its tests are not meant to pass**: running it finds 545 tests, of which 158 fail (assertions on
  purpose-built content, objects compared by reference), 276 pass and 111 are ignored (20 tests skipped by an `[Ignore]` on the method, its class or a base class, and 3 `Assert.Inconclusive`, that are the smell inputs, and all 88 `MysteryGuest` ones, see below). **Every corpus test that reads or writes a hard-coded path is marked `[Ignore("Smell input, not meant to run: it uses a hard-coded file path")]`**: all 88 `MysteryGuest` tests use hard-coded paths (mostly `C:\tmp\fake.log`, in a few also other files in `C:\tmp`), so running the corpus as a whole, or `dotnet test TestSmells.sln`, no longer touches the disk (before, those tests could create, truncate or overwrite the file where the folder exists and is writable). **A new corpus test that touches a hard-coded path must get the same `[Ignore]`** (a path hidden in a helper counts too); the analyzer tests only read these files as text, so the attribute does not change their expectations. `TestSmells.TestFixesCorpus` is not compiled and has no such path. Corpus methods marked `[TestMethod]` must be `public`, in a `public` class, returning `void` or `Task`: MSTest silently skips anything else at discovery (warnings `UTA001`/`UTA007`) and Visual Studio then lists it as not run. The 11 `async` MysteryGuest corpus methods used to be `async void` for that reason and never ran; they are now `async System.Threading.Tasks.Task` (fully qualified, so no `using` line shifts the expected spans) with an explicit `[Ignore]` so the skip is visible in the method and they stay off the disk. Four classes (`ObviousFail/isFalseTrue.cs`, `isTrueFalse.cs`, `MysteryGuest/editorconfig/ShouldIgnoreVar.cs`, `ShouldIgnoreArgument.cs`) used to be `internal`, which MSTest does not discover; they are `public` now, so they run too (all four fail here: two on their `Assert`, two because the hard-coded path does not exist). The `ObviousFail` ones have `...Fixed.cs` expected results that must keep the same `public` declaration. The compile warnings the corpus triggers on purpose (`CS0078`, `CS0168`, `CS0219`, `CS0414`) are suppressed in its csproj. Every class in it has a **unique name: the folder
  path and the file name joined with `_`** (`MagicNumber/AreEqual/ObjObj.cs` defines `Corpus.MagicNumber_AreEqual_ObjObj`; helper classes get `_<Helper>`, e.g. `..._ObjObj_Car`;
  namespaces were left as they were); **keep new classes unique, or the project stops compiling** (a duplicate gives `CS0101`). `TestSmells.TestFixesCorpus` is not compiled
  (`EnableDefaultCompileItems=false`, the `.cs` files are `None` items so they show up in Solution Explorer). The console tool analyzes `TestCorpus` too when run on this
  solution; `TestSmells.TestCorpus/.editorconfig` silences all 14 smells so they count as "hidden" (add a line there for every new smell). A code fix input and its `...Fixed.cs` file must define the same type (a fix does not rename classes), which is why the expected results
  live in `TestFixesCorpus`, where `X.cs` and `XFixed.cs` share class names and cannot be compiled together; when you rename a class in a `TestCorpus` input that has a fix
  test, rename it in the `...Fixed.cs` file too (`SameIdentifierFixed.cs` and `SameButWithCommentsFixed.cs` are separate files for that reason).
  Each test compiles just the files it reads. There is no project reference from `TestSmells.Test`; it reads the files from disk. A new smell folder or file
  needs no csproj change (the glob is `**\*.cs`).
- **`SmellVerifier.cs`** is the helper the tests use (`using static TestSmells.Test.SmellVerifier;`). A test is one expression:
  `VerifyAsync(Smell, Source("Foo.cs"), Diag(Smell, At(16, 13, 16, 31), "TestMethod1"))`, where `Smell` is a `const string` per test class and
  `Source(file)` is a one-line helper over `Corpus.Read(Smell, ...)` (reads `TestSmells.TestCorpus/<Smell>/...`; it finds that project by walking up from the
  build output until a folder has `TestSmells.TestCorpus/TestSmells.TestCorpus.csproj` as a child). Files in the fixes corpus are read with `FixSource(file)`, a
  helper over `Corpus.ReadFix(Smell, ...)`; a test class that reads from both has both helpers (the code fix test classes mostly do). Members: `At(...)` (1-based lines/columns, exclusive end column), `Diag(smell, location, messageArguments...)`
  (chain `.WithAdditionalLocation(...)` for `Diagnostic.AdditionalLocations`, as EagerTest and DuplicateAssert have), `VerifyAsync`, `VerifyWithOptionsAsync`
  (extra `.editorconfig` lines), `VerifyWithoutAssemblyAsync` (leaves one reference out, to test a compilation that lacks a symbol such as `Thread`), `VerifyWithLibraryAsync` (adds a second project that the source references), `VerifyFixAsync<TCodeFix>` (code fixes: the `...Fixed.cs` corpus file is the expected result) and
  `VerifyEmptyProgramAsync<TAnalyzer>` (smoke test). All of it is XML-documented for IntelliSense; what a smell's message
  arguments are is defined by its `AnalyzerMessageFormat` in `Resources.resx`.
  The helper compiles against `TestSmellReferenceAssembly.Assemblies()` (net10.0 ref pack + MSTest 3.1.1) and runs the `AnalyzerCompendium` with
  `TestOptions.EnableSingleDiagnosticForCompendium("<Smell>")`, so only the smell under test is on (all other Compendium IDs set to `none`). That
  `.editorconfig` is **generated from `new AnalyzerCompendium().SupportedDiagnostics`**, so a newly added smell is covered automatically, and an unknown ID throws
  (catches typos).
  `Diag` builds the expected result from the analyzer's rule (as the framework's own `Diagnostic(id)` does), so the framework compares the *formatted message
  text*: an argument the message template does not use is not checked (MysteryGuest passes the read method's name as an unused `{1}`, which the tests leave out).
  Line/column spans in expectations are tied to corpus file layout — editing a corpus file shifts them (compute them from the file on disk with a script, not by hand).
  `Corpus.Read`/`ReadFix` refuse a path that is spelled differently from the one on disk (`CorpusUnitTests`): the file system of Windows would accept `Cleantest.cs` for `CleanTest.cs`,
  and the test would then fail on Linux.
- `EmptyProgramUnitTests` is the one "empty program" smoke test for all smells (they share one analyzer; it runs without an MSTest reference, so it only
  exercises the early exit). `TestMethodFinderUnitTests` and `SettingSingletonUnitTests` are not about one smell, so they sit at the root of the project (a
  folder `TestMethodFinder` would make a namespace that hides the type); the former reads its input from a `TestCorpus/TestMethodFinder` folder, which is not a smell.
- The matrix classes (`MagicNumberAreEqual/AreNotEqualUnitTests`, `AssertionRouletteAssert/CollectionAssert/StringAssertUnitTest`) are written in the same
  style: one `VerifyAsync(...)` per case over a corpus file, with a `Source(...)` helper that adds the corpus sub-folder (`AreEqual`, `Assert/<Method>`, ...).
  A failing expectation throws `InvalidOperationException`, which MSTest reports as a failed test.
- The assertion-based smells (AssertionRoulette, DuplicateAssert, EagerTest, MagicNumber, ObviousFail, RedundantAssertion; UnknownTest and MysteryGuest in their own files) each have a corpus file
  (`Shapes.cs` or similar) with the same checks in a lambda, in a local function, through `using static` and after an `await`; SleepyTest has `Shapes.cs` too. `TestMethodFinderUnitTests` covers a custom
  `[TestClass]`/`[TestMethod]` subclass and a partial class (counted by the finder, analyzed through EmptyTest).
- `TestSmells.Test/.editorconfig` silences `UnknownTest` for the test project itself. It is picked up automatically (no csproj entry needed); this only
  shows up in the console tool's output (`UnknownTest` hits on this solution are counted as "hidden"), not in the unit tests. The other smells are not silenced there, so the console tool reports
  a few of them in the test project (11 at the moment: assertions without a message and tests that check more than one method); the tests do not need to be free of them.
- **No known-bug tests at the moment.** A behaviour bug found while reviewing an analyzer is first pinned down by a failing test marked `[TestCategory("KnownBug")]`, in the
  test class of the smell it concerns, reading a corpus file like the other tests; its comment says what is wrong and which expectations are assumptions. Run the suite without
  such tests with `--filter "TestCategory!=KnownBug"`. When the bug is fixed, remove the category and rewrite the comment to say what the test checks. All the earlier ones
  were fixed this way and stay as regular tests. `MagicNumberLiteralShapesUnitTests` is the class for the shapes of a number (negative, cast, parenthesized) and for what is checked (conditions, `delta`, `element`, zero);
  `[DataTestMethod]` being recognized is tested through EmptyTest, the simplest probe (`EmptyTestUnitTests`, `EmptyTest/DataTestMethod.cs`);
  `DuplicateAssert/AssertionsAcrossAThousandCharacters.cs` is laid out on purpose: a filler comment puts the first assertion at offset 951 and the second at 1008, so one
  position has three digits and the other four. Keep the first below 1000 and the second above it, also with CRLF line endings (they add a few characters).
## Adding a new smell (checklist)

1. Copy `TestSmells/TestSmells/_Replace` → `Compendium/<Smell>/`; rename the class, set `DiagnosticId`, fill `Resources.resx` (+ `.Designer.cs`
   and the `<Compile Update>`/`<EmbeddedResource Update>` entries in `TestSmells.csproj`).
2. Expose `internal static DiagnosticDescriptor Rule` and the registration/analysis method; add the rule to `ListOfDiagnostics()` and register it in
   `AnalyzerCompendium` inside the test-method symbol-start action.
3. Optional fix: add `<Smell>/…CodeFixProvider.cs` + `CodeFixResources.resx` in `TestSmells.CodeFixes` (and csproj entries).
4. Tests: `TestSmells.Test/<Smell>/…UnitTests.cs` written with `SmellVerifier` (see Test architecture) and its corpus files in `TestSmells.TestCorpus/<Smell>/` (each class named `<Smell>_<folders>_<file>`; code fix cases, input plus `...Fixed.cs`, in `TestSmells.TestFixesCorpus/<Smell>/`; no csproj or `TestOptions` change is needed), plus a `dotnet_diagnostic.<Smell>.severity = silent` line in `TestSmells.TestCorpus/.editorconfig`.
5. Update `README.md` tables.

## Conventions & gotchas

- Smell logic is built on **`IOperation`** trees (`OperationKind.Invocation`, `MethodBody`, etc.) plus attribute/`IMethodSymbol` matching by
  `SymbolEqualityComparer`; assertions are recognized by *symbol* against `Assert`, `StringAssert`, `CollectionAssert`
  (`TestUtils.AssertionMethodNames`), not by name text (except `UnknownTest`, which also treats any method whose name contains "assert", and not declared in `System`, as an assertion).
- Analyzers must run concurrently and must not throw (`AD0001` in the CLI means an analyzer crashed). Use `ConcurrentBag`/`ConcurrentDictionary` for state shared across actions.
- A base class in **another project of the solution** is a symbol with source that is not part of the compilation: `Compilation.GetSemanticModel` throws for its syntax, and so does reporting a diagnostic at a location in it. Check
  `Compilation.ContainsSyntaxTree` first, not only `DeclaringSyntaxReferences`. `VerifyWithLibraryAsync` tests this (General Fixture, Ignored Test, Sleepy Test and Unknown Test each have such a test).
- EagerTest takes the value argument of each assertion (`actual`, `value`, `condition`, `collection`, the `action` of `ThrowsException`, and both the `subset` and the `superset` of `IsSubsetOf` and `IsNotSubsetOf`, since either can be the result: the maintainer's choice, CR-09) and collects the **methods under test** in it: the
  outermost call that produces the value (`c.Build().IsValid()` is `IsValid`, `c.Add(Make(2), 3)` is `Add`: what a call is made on and its arguments only prepare it), or the method a method group
  names. It deliberately ignores methods in the `System` namespace and below, whichever assembly defines them (commit "Eager Test ignores System Methods"), the **helpers of
  the test** (methods of the test class or of a base class of it, local functions included: the maintainer's choice, CR-11), MSTest's own assertions (checking the exception that `Assert.ThrowsException` returns leads to the call in its action), and the implicit `Add` of a
  collection initializer, but looks through them (the lambda of `items.All(i => c.Check(i))`, the start of `c.Run().ToString()`, the argument of a `Round(c.Add(1, 2))` with a `Round` of the test class); the declarations inside a lambda body are not looked at, only what
  refers to them. A local is replaced by the values assigned to it **before** the reference (simple and compound assignments, initializers, deconstructions, `out`/`ref` arguments), and so are the
  locals in those, each assignment once; a local that is only what a call is made on (`o.IsValid()`) is not followed, one whose value is checked (`r.Size`) is. Fields are not followed, and neither is
  the `expected` side of an assertion (an expected value is usually a setup). Methods count once per containing type and name (overloads and generic instantiations are one), and an assertion
  without a value argument (`Fail`, `Inconclusive`) does not count towards "more than one assertion". Known limits: an assignment later in the source that runs before the assertion (in a loop) is
  not seen; a helper that is not the test's own (in another class) and wraps the call under test (`Helper(c.Add(1, 2))`) hides it, because only the outermost call counts; a helper of the test that
  makes the call itself hides it too, because bodies of helpers are not looked into; and a test class that derives from the class under test hides the methods it inherits from it.
- `OperationKey` and EagerTest's search for the calls in a value recurse over the operation tree, and that is deliberate: an assertion argument of thousands of non-constant terms (a concatenation
  `s + s + ...` of 10000) overflows the stack, which ends the whole process (the compiler or the IDE) and cannot be caught, but nobody writes such an assertion, so the simple versions were kept over an
  explicit stack (measured, then reverted; REVIEW_FINDINGS DA-05). There is no test for it either: every test runs all of the Compendium's actions whichever smell is enabled (the others only have
  their diagnostics silenced), so such an expression would crash the test host.
  Roslyn's own operation factory recurses on the receiver of a call and overflows at about 970 chained calls (`c.Me().Me()...`), before any analyzer runs and for every smell: nothing to do about that.
- A call with a `dynamic` argument is bound at run time: it is an `IDynamicInvocationOperation` (kind `DynamicInvocation`), not an
  `IInvocationOperation`, and has no target method. `TestUtils.CollectAssertions` recognizes such a call as an assertion by the type it is called on and its name
  (`IsDynamicAssertionCall`), so UnknownTest (also by the "assert" and `CustomAssertions` names), AssertionRoulette (counted, never reported: whether it takes a
  message is unknown) and DuplicateAssert (compared by syntax) see it. The smells that need the overload (MagicNumber, RedundantAssertion, ObviousFail, EagerTest) and
  SleepyTest does not (its analyzer only looks at bound calls and method references), nor does MysteryGuest (it looks at the `IInvocationOperation`s and `IObjectCreationOperation`s of the method).
- AssertionRoulette decides per call (`HasMessage`), not per overload: the call must pass the parameter named `message`, wherever it is (the
  `StringAssert.Contains/StartsWith/EndsWith` overloads with a `StringComparison` have it before that, so it is not always last), and a constant null, empty or
  white-space message, or `string.Empty`, counts as none. The code fix follows the same facts: it fills in an empty message, otherwise it adds one, `"TODO: message"` in both cases (a placeholder for the user to replace: the analyzer accepts it, the maintainer's choice, CR-04),
  where the overload that has one puts it (found by comparing parameter lists, `MessageIndex`), and by name when the call has named arguments (a positional
  argument after out-of-order named ones does not compile).
- DuplicateAssert groups the assertions of a test by `AssertionKey`: the same assertion method (any overload) with arguments that `OperationKey` finds equivalent, leaving out the
  `message` and `parameters` of the call. So a message or `this.` does not hide a duplicate, a same-named local in another scope is not one, and swapped arguments are not one. `Assert.Fail`
  and `Assert.Inconclusive` check no condition and are skipped; an assertion inside a duplicate assertion (the lambdas of two identical `ThrowsException` calls) is not reported again.
  A call with a `dynamic` argument has no overload, so it is compared by its source tokens, message included. Repeating an assertion after the state changed is still reported
  (`DoubleDiagnostic`; that would take data flow), and so are duplicates in the two branches of an `if`.
  The same check with other values (another expected value, another input) is not reported, also the maintainer's choice (CR-06).
- ConditionalTest reports `if` and `?:`, `for`/`while`/`do`, and `switch` statements and expressions; **not `foreach`** (also `await foreach`), a choice pinned by
  `Foreach`/`AwaitForeach`. A chain counts once: an `if` or `?:` that is the else branch of another (`WhenFalse` of its parent conditional) is skipped, because the first
  one already covers it. An `if` inside a block, even an else block, is not a chain and is reported on its own.
- ObviousFail reports some of the assertions that can only fail, not all of them (see "Not reported" below). (1) An `Assert.IsTrue`/`IsFalse` whose `condition` (found by parameter) is a constant that makes it fail: a literal, a negation, a comparison, a `const` (`ConstantValue`). For the `bool?`
  overloads `null` fails both (checked on MSTest 3.1.1: `IsTrue(null)` and `IsFalse(null)` throw), and `(bool?)false` is no constant for the compiler, so the conversions without a user-defined operator are looked
  through to the constant under them (`NullableCondition`). (2) An `AreNotEqual` (`Assert` and `CollectionAssert`), `Assert.AreNotSame`, `CollectionAssert.AreNotEquivalent` or `IsNotSubsetOf` whose two compared arguments (by
  parameter name: `notExpected`/`expected`, `actual`, `subset`, `superset`) are the same side-effect-free expression (`TestUtils.ComparedArgumentsAreTheSameValue`, the rules of RedundantAssertion's first point): a value is equal to,
  equivalent to and a subset of itself, so these always fail. They were RedundantAssertion's, and its fix removed them, which turned a failing test into a passing one. **Boxing:** each argument of a value type is boxed into a new object, so
  `AreNotSame(i, i)` passes (RedundantAssertion's) and **`AreSame(i, i)` fails** (ObviousFail's, (3)); `AreNotSame` is reported for a reference (`TestUtils.IsReferenceOrNull`), `AreSame` for a value type (`TestUtils.IsBoxedValue`), and neither for a `Nullable` (a null `int?`
  boxes to null, the same reference as null: `AreSame(n, n)` passes, `AreNotSame(n, n)` fails) nor for an unconstrained type parameter (all checked on MSTest 3.1.1 with a throwaway program). **The `delta` overloads** (`float`, `double`, `decimal`, `long`) give the same value the outcome
  that it gets without a delta only for a constant delta that is not negative and, for `float`/`double`, a value that is a constant and no NaN (`TestUtils.ComparedArgumentsAreTheSameValue` checks it for both smells): with a negative delta `AreNotEqual(x, x, d)` passes and `AreEqual(x, x, d)`
  fails, and a NaN is equal to itself only without a delta (`AreNotEqual(nan, nan, 0.1)` passes). (3) `Assert.AreSame` of a value of a value type. **Not reported:** assertions that pass (`IsTrue(true)`, see RedundantAssertion) and other assertions
  that always fail (`AreEqual(1, 2)`, `IsNull("x")`, `IsNotNull(null)`, `AreNotEqual(1, 1L)`, which are not the same expression); the README says so. An identity cast on a reference (`AreNotSame((object)o, o)`) is a different `OperationKey` from `o`, so it is not seen either. The message argument is the invocation on one line (`TestUtils.OneLine`; a comment is left out).
  **The fix** keeps the call as written and only renames the method (`Assert.IsTrue` → `Assert.Fail`, also through an alias, a qualified name or a `using static`) and removes every argument but `message` and `parameters`: the `condition`, or
  the two compared values and what else the overload takes (a `delta`, `ignoreCase`, a comparer), wherever they are (they can be named and written after the message), found through the semantic model; comments around the call stay. It used
  to write a new `Assert.Fail(...)` that dropped the first argument whatever it was, the comment above the statement, and the receiver. A `CollectionAssert` call has no `Fail`, so its receiver is written `Assert`: only for `CollectionAssert.X` or
  `Namespace.CollectionAssert.X` and when `Assert` means the MSTest type there (`LookupNamespacesAndTypes`); no fix is offered for a `CollectionAssert` that is an alias or a `using static`, or where `Assert` is another type (`NoFixWhereAssertCannotBeWritten`).
  Its title in the light bulb is "Replace assertion with Assert.Fail()" (it was the template's "Make uppercase").
- RedundantAssertion reports an assertion that can only pass (its fix removes the assertion, so an assertion that can fail must never be reported). (1) A comparison (`AreEqual`, `AreSame`, `AreNotSame`, `AreEquivalent`, `IsSubsetOf`, `StringAssert.Contains`/`StartsWith`/`EndsWith`; the two compared arguments are found by
  parameter name; the ones that want two different values, `AreNotEqual` and the like, are ObviousFail's when they get the same value twice) whose arguments have the same `OperationKey` (so `f` = `this.f`, `x` = `(object)x`, `1` = `2 - 1`;
  argument names, whitespace, comments and parentheses do not matter) **and** are side-effect free (`IsSideEffectFree`): constants, locals, parameters, fields, `this`, `typeof`, `default`, array elements, and built-in
  conversions and operators over those, **and** the assertion then passes (`ComparisonAlwaysPasses`; probed on MSTest 3.1.1): `AreSame` only for a reference or null (a value of a value type is boxed twice and `AreSame(i, i)` fails: ObviousFail's) and `AreNotSame` only for a value of a value type
  (the mirror case; neither for a `Nullable` or an unconstrained type parameter); `StringAssert.Contains`/`StartsWith`/`EndsWith` and `CollectionAssert.IsSubsetOf` not for a constant null (`StartsWith(null, null)` fails, unlike `AreEqual(null, null)` and `AreEquivalent(null, null)`); the `delta` overloads of `AreEqual`
  only for a constant delta that is not negative and, for `float`/`double`, a constant value that is no NaN (`AreEqual(nan, nan, 0.1)` and a negative delta fail; see ObviousFail for the same rule on its side). Not a call, an object or array creation, `i++`, a string concatenation or interpolation, a user-defined operator, or **a property or indexer**: a getter can run any code
  (`Singleton.Instance` twice is the test that it is always the same one), so `AreEqual(a.Count, a.Count)` is not reported either (the maintainer's choice, RA-01). (2) `IsTrue`/`IsFalse` with a constant condition that makes it
  pass (`TestUtils.ConstantValueThroughConversions`, so `(bool?)true` too) and `IsNull` of a constant null (RA-03). These constants are reported on purpose, although the smell is usually described as an object compared with itself (the maintainer's choice, CR-27). The message's `{2}` says which: "identical arguments" or "a constant that always passes". `IsNotNull` is not
  looked at, and a constant that makes the assertion fail is ObviousFail's. Not seen: an aliased local (`var b = a; AreSame(a, b)`: needs data flow, and a struct copy is not the same value). **The fix** removes the statement,
  and is only offered for a statement of a block or a switch section (an `if` body or a labeled statement has nothing to be removed from: `RemoveNode` throws); `KeepUnbalancedDirectives` keeps an `#if` whose `#endif` is outside
  the statement, so the file still compiles (it leaves a blank line there). The comments of the statement go with it.
- IgnoredTest reports each pair of a test method and an `[Ignore]` that ignores it, at the attribute (so the attribute of a class is reported once for each of its tests). MSTest 3.1.1 skips a test
  when its method, its class **or any base class** of the `[TestClass]` it runs in has `[Ignore]` (checked by running throwaway corpus classes: the tests of a derived class are skipped by an `[Ignore]`
  on the base, and the inherited tests by one on the derived class). Two symbol actions split the pairs without overlap: `CheckMethodSymbol` takes the method's own attribute and the ones on the base
  classes of its class, `CheckTypeSymbol` the attribute of a class for the tests declared in it and in its base classes. An `[Ignore]` on a concrete class without `[TestClass]` that nothing derives from
  ignores nothing (its tests are not test methods, see `TestMethodFinder`). An `[Ignore]` on a class in a DLL (no location) or in another project of the solution (Roslyn does not allow a diagnostic there) is skipped (`IgnoredBaseClassInAnotherProject`). The code fix removes the attribute, so one fix serves all
  the tests that a class attribute is reported for (fix all included, `IgnoredTestCodefixUnitTests.IgnoredClass`). GeneralFixture leaves out the tests of a class that has an `[Ignore]`d base class too.
- MagicNumber reports **a number written out** in what an assertion checks: `expected`, `notExpected`, `actual` and `delta` of `AreEqual`/`AreNotEqual`, `element` of `CollectionAssert.Contains`/`DoesNotContain` (found by
  parameter, wherever it is written), and the numbers that the `condition` of `IsTrue`/`IsFalse` compares with (the maintainer's choice, CR-18). "Written out" is a numeric literal, or a constant expression made of numeric
  literals only (`5 * 2`, `~5`, `-(2 + 3)`), under any number of casts (also the implicit conversion to the parameter type), parentheses, unary `-`/`+` and `checked` (`IsMagicNumber`). The operators are the arithmetic,
  bitwise and shift ones. **Zero is never a magic number** (any numeric type, also `-0` and `5 - 5`: the maintainer's choice, CR-18). Not reported: a char, string, bool or null literal, a comparison, and anything with a name or
  a variable in it (`Ten * 2`, `int.MaxValue`, `sizeof(int)`: the number has a name, or is not a constant). A literal is recognized by its constant value, not by its syntax (the compiler's literal for `-2147483648` has the
  minus in its syntax). **In a condition** (`ComparedNumbers`) "compares with" means a side of `==`, `!=`, `<`, `<=`, `>`, `>=`, a constant or relational pattern (also in a property pattern), or what is given to a method
  called `Equals` or `Contains`; `!`, `&&`, `||`, the boolean `&`/`|`/`^`, `?:` and `??` are looked through. A number that is calculated with (`x == y + 1`), an index or the input of another call is not, as in an argument of
  `AreEqual`; tuple comparisons are not looked into. The report is on the **expression** (for an argument without its name: `expected: 5` gives `5`), and that text is the message argument. The diagnostic property
  `ConstantName` tells the code fix what to call the constant (the maintainer's choice, CR-20): a prefix (the parameter name,
  or `expected` for a number in a condition) followed by the last name of what the number is compared with (`cart.Total()` gives `expectedTotal`; the other argument of `AreEqual`/`AreNotEqual`, the other side of a
  comparison or `Equals`, the value or property of a pattern), leaving out a leading `_`, `Get`, `actual` or `expected` and a trailing `Async`. The prefix alone when there is no such name, and always for `delta`, `element` and `Contains`. The fix declares it before the closest statement that is in a block or switch section (none is
  offered in an expression-bodied method), replaces only the number, and takes `expected1`, `expected2`, ... when the method already uses the name (any identifier but the names of named arguments). It has its own
  `FixAllProvider` that fixes a document at once, so two constants never get the same name. Other assertions (`AreSame`) are not checked; the README says so.
- MysteryGuest analyzes a test method as a whole, and also the `[TestInitialize]`/`[ClassInitialize]` methods of a test class (a read in the setup is a Mystery Guest for all the tests; the diagnostic is in the setup method and names it). A setup method is found by the attribute on the method itself, like a test method: MSTest 3.1.1 runs an override only when it has `[TestInitialize]` itself
  (then it runs in place of the method it overrides), and runs nothing when it has not (checked with a throwaway class), so a read in an override without the attribute is not reported, and the base method is, because it runs for the classes that do not override it (`OverriddenSetup`).
  `FileSymbols.Classify` sorts each call and object creation into a **read** (opens or reads a file by its path, or lists a folder: `File.ReadAll*`/`ReadLines*`/`OpenRead`/`OpenText`,
  `Directory.Get*`/`Enumerate*`, `FileInfo.OpenRead`/`OpenText`, the `DirectoryInfo` listings, `new StreamReader(path)`, `new FileStream(path, FileMode.Open)`), a **write**, or a **read on a `FileStream`**. `File.Exists` and `Directory.Exists` are not reads, as nothing is opened (the maintainer's choice, CR-23).
  `File.Open`/`OpenHandle`, `FileInfo.Open` and `new FileStream(path, mode)` read for `FileMode.Open` (also when the mode is not a constant) and write for any other mode. Writes: the `File.*` writers and `Copy`/`Move`/`Replace`,
  `Directory.CreateDirectory`/`Move`, the `FileInfo`/`DirectoryInfo` creators, `new StreamWriter(path)` and the `FileStream` writes. **In a method that writes, only a read of a fixed path that the method does not write is reported** (the maintainer's choice, CR-21; a method without
  writes has all its reads reported). A path is fixed when it is written out in the method (`WrittenOutPaths`): a constant, a local that is only given such values, strings put together from these with `+`, interpolation or
  `Path.Combine`/`Join`, and the path that a `FileInfo`, `DirectoryInfo` or stream is made from; a field, a parameter or any other call makes it computed. Paths are compared without case and with one kind of slash. **A copy,
  move or replacement reads its source** (`IsCopy`: it has a destination parameter), so `File.Copy(@"C:\data\x", temp)` is reported, and it writes its destinations only; the other writes write their `path` argument and their instance.
  Only the writes in the method itself are seen, not the ones in a helper that it calls (`WriteInHelperIsNotSeen`). **One diagnostic per opened file, at the opening**: a read call on a `FileStream` that the method opened into a local, or that is the opening itself
  (`File.OpenRead(p).Read(...)`), is not reported again; a call on a `FileStream` that comes from elsewhere (a field) is reported at the call; reads on a `Stream`, a `StreamReader` or any other instance are not recognized, only their
  opening is. A subclass of `FileStream`/`StreamReader`/`StreamWriter` is not an opening (it does its own thing). Not reported: a read in the action of `Assert.ThrowsException<FileNotFoundException>` or `<DirectoryNotFoundException>`
  (`ExpectsMissingFile`: the test expects the file to be missing), and a read of a file of the `IgnoredFiles` setting: a string literal **in the path of that read** (its arguments and its instance, of a copy only the source, and the values that the local variables in them
  were given by their declaration or by an assignment) contains an entry, compared with `OrdinalIgnoreCase`; literals elsewhere in the method or in an attribute, and constants that the method refers to, do not count. Not detected:
  databases, web calls and other resources, files loaded in another way (`XDocument.Load`, `ZipFile.OpenRead`: the maintainer chose to say so in the descriptions rather than to add them, CR-22), `File.Delete`, the `FileInfo.Exists`/`Length` properties, a method group called through a delegate, `[AssemblyInitialize]`, `FileStreamOptions`. In the corpus, a `[ClassInitialize]` or `[TestInitialize]` that reads a file
  is fine because all the tests of its class are `[Ignore]`d (MSTest runs an initializer only when it runs a test of the class); do **not** put an `[AssemblyInitialize]` with a read there, it would run for the whole corpus. The compilation
  of the tests has no `TestContext` (it is only in the package's build folder), so the `[ClassInitialize]` test expects the compiler error `CS0246` (`MysteryGuestSetupUnitTests.ClassInitialize`).
- ExceptionHandling reports every `throw` (statement or expression) and every `try` **that has a `catch`**; a `try`/`finally` is cleanup and is not reported (a `try`/`finally` inside a `try`/`catch`
  neither). Two throws are not reported: one in the lambda that is the action argument of `Assert.ThrowsException`/`ThrowsExceptionAsync` (anywhere in that lambda, nested lambdas included: it is
  what the smell asks for), and `throw new NotImplementedException()`, what the EmptyTest code fix writes, so that fix does not trade one warning for another. The symbols come from
  `ExceptionHandlingAnalyzer.Symbols`, per compilation. A throw in any other lambda is reported (`ThrowInOtherLambda`).
- EmptyTest reports a test whose block body **does nothing** (`EmptyTestAnalyzer.DoesNothing`): no statements, or only an empty statement (`;`), a bare `return;`, a local declared
  without an initializer or with a constant one (`int x = 0;`), or a block (nested too) made of those. Anything else counts as doing something: a call, an assignment, a local
  whose initializer is not a constant (`int y = x;`, `int z = F();`), a local function, `yield`. An expression body (`=> ...`) is never empty. Its code fix puts
  `throw new NotImplementedException();` **first** (a `return;` in front of it would end the test before it throws) and leaves the statements that do nothing after it; a body with
  statements is formatted as a whole (`EmptyTest/BareReturn.cs`, `CombinedBody.cs`), one with only comments keeps the comments above the `throw`.
- SleepyTest reports a call to a `Thread.Sleep` overload or to a `Task.Delay` overload, at the invocation (so `await Task.Delay(1)` is at `Task.Delay(1)`), wherever it is in the test method: lambdas, local
  functions, `using static` and qualified names included. The message's `{1}` is `Thread.Sleep` or `Task.Delay` (the methods are those of `SleepyTestAnalyzer.RelevantMethods`, a `HashSet` per compilation). **The `Task.Delay` overloads with a
  `TimeProvider` parameter are not reported** (a fake clock does not wait for real; `TimeProvider.System` passed on explicitly is therefore missed). What waits for a condition or an event (`SpinWait.SpinUntil`,
  `WaitOne(timeout)`, `Task.Wait(timeout)`, `Thread.Join(timeout)`) returns as soon as it holds, so it is the cure for a sleep and not reported; `Thread.SpinWait` and `Thread.Yield` neither. **A sleep in a helper is
  reported in the test** (the maintainer's choice, CR-29): at the call or method group, with `Thread.Sleep through 'Pause'` as `{1}`. A helper is a method with code of the test class or of a base class of it, followed through other helpers
  (`HelperMethods`, shared with UnknownTest); not a method of another class, not a property or a constructor, and **not a base class in another project**: its syntax tree is not part of the compilation,
  and `GetSemanticModel` throws for it, so check `ContainsSyntaxTree` first (`AHelperOfABaseClassInAnotherProjectIsNotFollowed`, with `VerifyWithLibraryAsync`). A sleep in `[TestInitialize]`, `[TestCleanup]`, `[ClassCleanup]` is not reported
  (not test methods, the maintainer's choice, SL-02; `SetupAndCleanupAreNotAnalyzed`).
- UnknownTest reports a test method none of whose calls is an assertion, **nor uses a helper that makes one** (`HelperMethods`, the maintainer's choice, CR-30; `CustomAssertions` applies in helpers too, read from the options of the helper's file).
  An assertion method that is passed on (`items.ForEach(Assert.IsNotNull)`) counts as well (`AssertionsInHelpersCount`). A call is one when it is a method of `Assert`/`StringAssert`/`CollectionAssert` in `AssertionMethodNames` (`Assert.Fail` and `Assert.Inconclusive` too: a
  placeholder test that says so is not an unknown test, `FailAndInconclusiveAreAssertions`), **or** its name contains "assert" in any case (`NameContainsAssert`, ordinal: a heuristic for helper assertions, so `GetAssertionCount()` counts too)
  **unless the method is declared in `System` or below** (`Debug.Assert`, `Trace.Assert`: `TestUtils.IsSystemMethod`; for a call with a dynamic argument, by the type it is called on), **or** its name is in `CustomAssertions`, compared
  **without regard to case** (UT-05; the user's word, so it counts for a `System` method too). A call that does not bind (an `IInvalidOperation` whose syntax is an invocation: code that is being typed) counts as an assertion as well, so the
  test is not reported while its code is incomplete. **Not reported at all:** an abstract or extern method (no body) and a method with `[ExpectedException]` or any attribute derived from `ExpectedExceptionBaseAttribute` (looked up
  in the compilation, a compilation without it has no such tests; only the attributes of the method itself). The assertions of other libraries (FluentAssertions' `Should`, Shouldly's `ShouldBe`, Moq's `Verify`, NUnit, xUnit) are not
  recognized: the README says to list their names in `CustomAssertions` (UT-02: the maintainer chose documentation over built-in lists). Limits: a call counts whether or not it runs (an assertion in a lambda or local function that nothing
  calls counts: that would take data flow, UT-03), and a helper **in another class** (or in a base class in another project, `AHelperOfABaseClassInAnotherProjectIsNotFollowed`) with none of these names is only seen through `CustomAssertions`. The settings are read from the `.editorconfig` that applies to each file (`CustomAssertionsOfAnotherFileDoNotApply`: a section for another file does not count). The two sources that do not compile cleanly are inline strings in `UnknownTestUnitTests`, not corpus files: the
  unbound calls (`UnboundCallsAreNotReported`) and the dynamic `Debug.Assert`, which the compiler warns about (CS1974; the corpus project builds without warnings).
- Generated code is not analyzed (`GeneratedCodeAnalysisFlags.None`).
- The analyzer and code-fix projects set `<LangVersion>latest</LangVersion>` (the `netstandard2.0` default would be C# 7.3), so modern C# syntax is fine there;
  APIs that need a newer runtime than `netstandard2.0` are not.
- Release metadata: the NuGet package (`TestSmells.Package.csproj`: version, authors, copyright, repository URL `github.com/jfabry/MSTestSmells`) and the VSIX
  (`source.extension.vsixmanifest`: `Identity Version`) are versioned separately — currently both 2.0.0 — so bump both together. The MIT `LICENSE` file at the repo
  root backs the package's `PackageLicenseExpression`; keep its copyright line in step with `<Copyright>`. The VSIX `Publisher` is `Francisco Ortiz, Johan Fabry` (matches the package authors).
- **The build is warning-free** (`dotnet build` of the test, console and package projects reports 0 warnings; the VSIX build also shows none). Keep it that way. The only
  suppressions are deliberate and commented in the csproj files: `RS2008` (no analyzer release tracking) in `TestSmells.csproj`, `NU1701` (Visual Studio SDK
  packages are .NET Framework assemblies used from netstandard2.0; a project's `NoWarn` for it propagates to the projects that reference it) in `TestSmells.CodeFixes.csproj`,
  `MSB3277` (benign `System.Collections.Immutable` mismatch) in `TestSmells.Test.csproj`, and `CS0078`/`CS0168`/`CS0219`/`CS0414` (the corpus is sloppy code on purpose) in
  `TestSmells.TestCorpus.csproj`. The console project has nullable reference types enabled, so keep it clean of `CS86xx`.
- `AssertionRouletteCodeFixProvider`'s `CustomOperation.Apply` starts the editor-selection step as fire-and-forget (no `async void`, exceptions swallowed) so that
  selecting text can never block or crash the host while applying the fix.
- Many source files start with a UTF-8 BOM; preserve a file's existing BOM/line endings when editing.
- `.Designer.cs` files are auto-generated by `ResXFileCodeGenerator`; edit the `.resx` and keep the Designer in step manually if not building in Visual Studio.
  Only the doc comments above each property depend on the `.resx` text (the code itself looks values up by name). The generator writes each comment as
  `Looks up a localized string similar to <XML-escaped value>.` — it always appends a period, so a value that already ends with one gets `..` — and a mismatch
  is harmless to the build but shows up as diff noise whenever Visual Studio regenerates the file. All 53 comments currently match their `.resx` values.
- Git: default branch `master`; history is short, informal commit messages.
