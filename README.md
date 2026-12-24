# MSTestSmells

This is a set of Visual Studio analyzers and codefixes for detecting test smells in projects made with the testing framework MSTest.

## Requirements
The analyzers are built against Roslyn 5.6, so the compiler that runs them must be at least that new:

| How you use it | Requirement |
|----------------|-------------|
| Visual Studio extension (VSIX) | Visual Studio 2026, version 18.12 or newer (64-bit). |
| NuGet package | A .NET SDK whose compiler is Roslyn 5.6 or newer, for example SDK 10.0.301 or later. With an older SDK (such as 10.0.115) the build reports warning `CS9057` and the analyzers are skipped. |
| Command line tool | The .NET 10 SDK. |

The analyzers target the MSTest 3.x assertion API (`Microsoft.VisualStudio.TestTools.UnitTesting`). Support for MSTest 4 has not been verified yet.

## Detected Smells:
| Test smell      | Description                                                                               |
|------------------------|------------------------------------------------------------------------------------|
| Assertion Roulette     | The test has more than one assert, and some of them have no message (or a null, empty or white-space one, also `string.Empty`). |
| Conditional Test Logic | The test has an `if` or `?:`, a `switch` (statement or expression), or a `for`, `while` or `do` loop. An `else if` chain counts once; `foreach` is not reported. |
| Duplicate Assert       | The test repeats an assertion within the same test method: the same assertion method with equivalent arguments (with or without a message; `Fail` and `Inconclusive` check no condition). Assertions that check the same condition with different values are not reported. |
| Eager Test             | The test has multiple assertions, and they check the results of more than one method (a method is the call that produces the checked value, not the calls that only prepare it; helpers declared in the test class or its base classes, and local functions, do not count, but what is passed to them does). |
| Empty Test             | The test contains no executable statements: its body is empty, or only has statements that do nothing (`;`, `return;`, an empty block, a local declared without a value or set to a constant). |
| Exception Handling     | The test throws an exception or catches one (a `try` with a `catch`). Not reported: a `try`/`finally` without `catch`, a `throw` in the action of `Assert.ThrowsException`, and `throw new NotImplementedException()`. |
| General Fixture        | The setup of the test class (its constructor, `[TestInitialize]` or `[ClassInitialize]`) sets variables (fields or auto-properties, also in a helper or a base class) that a test does not use. Field initializers are not counted as setup, and neither is keeping the `TestContext`. What a test uses includes what its helpers and properties use, and what a variable was set up from (`_sut = new Sut(_mock)` uses `_mock`). Ignored tests are not compared. What a base class in another project sets up or uses is not seen. |
| Ignored Test           | The test has the \[Ignore\] attribute, or its class or a base class has (which ignores all the tests in it). An `[Ignore]` on a base class in another project is not reported. |
| Magic Number Test      | An assertion gets a number written out: a numeric literal (also negative, cast or in parentheses) or a constant expression made of literals only (`5 * 2`, `~5`). Checked: the values and the `delta` of `AreEqual` and `AreNotEqual`, the element of `CollectionAssert.Contains` and `DoesNotContain`, and the numbers that the condition of `IsTrue` or `IsFalse` compares with (`count == 3`, `x is > 5`, `x.Equals(7)`). Not reported: zero; a number that a condition only calculates with, uses as an index or passes to another method (`items[1]`, `Find(42)`); other assertions (`AreSame`); strings, characters and booleans; and numbers that have a name (a constant, `int.MaxValue`, `sizeof(int)`). |
| Mystery Guest          | The test, or the `[TestInitialize]`/`[ClassInitialize]` setup of its class, uses an external file or folder: it opens or reads a file by its path (`File.ReadAllText`, `File.OpenText`, `new StreamReader(path)`, `new FileStream(path, FileMode.Open)`, ...), or lists a folder. Only checking that a file or folder exists (`File.Exists`, `Directory.Exists`) is not reported. Copying or moving a file counts as reading it. A method that writes files itself (`File.WriteAllText`, `File.Copy`, `new StreamWriter(path)`, `Directory.CreateDirectory`, ...; a helper that writes is not followed) is only reported for a path that is written out in it and that it does not write: a text or constant, also through a local variable, `+` or `Path.Combine`. A computed path (`Path.GetTempFileName()`, a field, a parameter) is then not reported. Also not reported: a read that expects the file to be missing (`Assert.ThrowsException<FileNotFoundException>`), and the files of the `IgnoredFiles` setting. A file that is opened and then read is reported once, where it is opened. Only what is done with the methods and constructors of `File`, `Directory`, `FileInfo`, `DirectoryInfo`, `FileStream`, `StreamReader` and `StreamWriter` is detected: not databases, web calls, files loaded in another way (`XDocument.Load`, `ZipFile.OpenRead`) or the properties of `FileInfo` (`Exists`, `Length`). |
| Redundant Assertion    | The test has an assertion whose outcome is known beforehand: it compares an object with itself (`Assert.AreEqual(x, x)`, also `AreSame`, `IsSubsetOf`, `StringAssert.Contains`, ... and `f` against `this.f`), or it tests a constant that always passes (`IsTrue(true)`, `IsFalse(1 > 2)`, `IsNull(null)`). Only expressions without side effects count as the same object: variables, fields, constants, `typeof`, array elements and operators over those. Not a call (`Guid.NewGuid()`, `a.ToArray()`), an object creation (`new Point(1, 2)` twice), `i++` or a property (a getter can run any code, so `Singleton.Instance` twice is not reported). An alias of a variable (`var b = a;`) is not followed. Only what always passes is reported, and the fix removes the assertion, so these are left out because they can fail: `AreSame` of a value of a value type (each argument is boxed into a new object, so `AreSame(i, i)` fails: it is Obvious Fail's, and `AreNotSame(i, i)` is the one reported here), `AreSame` and `AreNotSame` of a nullable or of a value of an unconstrained type parameter (a null `int?` is boxed to `null`, which is the same reference as `null`), `StringAssert.Contains`, `StartsWith` and `EndsWith` and `CollectionAssert.IsSubsetOf` of a constant `null`, and the `delta` overloads of `AreEqual` unless the delta is a constant that is not negative and, for a `float` or `double`, the value is a constant that is not NaN (a NaN is equal to itself only without a delta). The assertions that fail when they get the same value twice (`AreNotEqual(x, x)`) are Obvious Fail's. |
| Sleepy Test            | The test waits for a fixed amount of time: it calls `Thread.Sleep` (any overload) or `Task.Delay` (awaited or not, also in a lambda or a local function). A sleep in a helper method of the test class or of a base class of it is reported too, where the test calls or passes on the helper, also through other helpers. Not reported: waiting for a condition or an event (`SpinWait.SpinUntil`, `WaitOne(timeout)`, `Task.Wait(timeout)`), the `Task.Delay` overloads that take a `TimeProvider` (with a fake clock they do not wait for real), a sleep in a `[TestInitialize]`, `[TestCleanup]` or other setup/cleanup method (they are not tests), and a sleep in a method of another class, or of a base class in another project. |
| Unknown Test           | The test does not have any assertion. A call counts as an assertion when it is one of the `Assert`, `StringAssert` or `CollectionAssert` methods (`Assert.Fail` and `Assert.Inconclusive` too), when its name contains "assert" in any case (helper assertion methods such as `AssertValid` or `CheckAssertions`; not the methods of the `System` namespace, so `Debug.Assert` and `Trace.Assert` are no assertions), or when its name is in the `CustomAssertions` setting. A call that does not compile (yet) counts too. Such a call in a helper method of the test class or of a base class of it counts too, also through other helpers, and so does an assertion method that is passed on (`items.ForEach(Assert.IsNotNull)`). A helper in another class is not looked into, nor is a base class in another project. Not reported: a test with `[ExpectedException]` (or an attribute derived from `ExpectedExceptionBaseAttribute`: the attribute is the assertion) and an abstract test method (it has no body). The assertions of other libraries (FluentAssertions, Shouldly, Moq, NSubstitute, NUnit, xUnit, ...) are not known: list them in `CustomAssertions`. Every call counts, also one that never runs (in a lambda or local function that nothing calls). |
| Obvious Fail           | The test has an assertion that can only fail: an `Assert.IsTrue` or `Assert.IsFalse` whose condition is a constant that makes it fail (`IsTrue(false)`, `IsFalse(true)`, also as a constant expression such as `IsTrue(1 > 2)` or a `const`, and `null` or `(bool?)false` for a `bool?` condition), or an `AreNotEqual`, `AreNotSame`, `AreNotEquivalent` or `IsNotSubsetOf` that gets the same expression twice, as described for Redundant Assertion (`Assert.AreNotEqual(x, x)`; `AreNotSame` only for a reference, because a value of a value type is boxed into a new object for each argument, so that `AreNotSame(i, i)` passes), or an `Assert.AreSame` of such a value of a value type (`AreSame(i, i)`: the two boxes are never the same object). The `delta` overloads are reported only when the delta is a constant that is not negative and, for a `float` or `double`, the value is a constant that is not NaN (`AreNotEqual(1.0, 1.0, 0.1)`): with a negative delta or a NaN they pass. A nullable or a value of an unconstrained type parameter is not reported for `AreSame`/`AreNotSame`. Other assertions that always fail (`Assert.AreEqual(1, 2)`, `Assert.IsNull("x")`) and assertions that always pass (`IsTrue(true)`) are not reported. |

## Fixed Smells
| Test smell      | Description                                                                               |
|------------------------|------------------------------------------------------------------------------------|
| Assertion Roulette     | Add a placeholder message argument, `"TODO: message"` (fills in an empty one). Replace it with what the assertion checks.        |
| Eager Test             | Extract the test into multiple tests, one per assertion. You may want to merge the ones that check the same method.   |
| Empty Test             | Add NotImplementedException (as the first statement of the test), so that the test fails until it is written.   |
| Ignored Test           | Remove \[Ignore\] attribute.                                               |
| Magic Number Test      | Extract local constant, named after what the number is compared with (`expectedTotal` for `cart.Total()`). |
| Redundant Assertion    | Remove redundant assertion (when it is a statement of a block, not the body of an `if` or a loop).      |
| Obvious Fail           | Replace assertion with Assert.Fail(), keeping its message and the comments around it.          |

## .editorconfig Settings
Apart from the default warning level of each analyzer, there are 2 additional configurations that can be set:
### dotnet_diagnostic.MysteryGuest.IgnoredFiles
`dotnet_diagnostic.MysteryGuest.IgnoredFiles = file1, file2, etc`

This setting allows for a comma-separated list of filenames to ignore when checking for external files. Specifically, a file access is ignored when a string literal in its path argument (or in the value of the variable that holds the path: its declaration and its assignments in the method) contains one of the entries, without regard to case. Other string literals in the method (an assertion, an attribute) and constants that the method refers to do not count.

### dotnet_diagnostic.UnknownTest.CustomAssertions
`dotnet_diagnostic.UnknownTest.CustomAssertions = methodname1, methodname2, etc`

This setting allows for a comma-separated list of helper assertion methods to take into account when checking for tests without assertions. Helpers of the test class and of its base classes that assert are recognized by themselves; the setting is for helpers in other classes and for other libraries. Only the name must be provided, and it is compared without regard to case. For example, `TestUtils.ListChecker(IEnumerable<int> intlist)` should be passed as simply `ListChecker`. A name matches every method with that name, whatever its class.

This is also how assertions of other libraries are made known, by the method that every assertion goes through. For example `dotnet_diagnostic.UnknownTest.CustomAssertions = Should, Verify, Received, ShouldBe, ShouldNotBe` covers `actual.Should().Be(1)` (FluentAssertions: every assertion starts with `Should`), `mock.Verify(...)` (Moq), `substitute.Received()` (NSubstitute) and `x.ShouldBe(1)` (Shouldly, which has a method of its own for each assertion: list the ones you use). See the documentation of the library for the names.

## Command line tool
Apart from the in-editor analyzers, a command line analysis tool is included.

The tool targets .NET 10 and is run as follows: `dotnet run --project TestSmells.Console -- -s <path to solution>`
(or `dotnet TestSmells.Console.dll -s <path to solution>` from a build output folder).
There are multiple parameters that can be given to the tool in order to further customize the results:
  - **--solution, -s:** Absolute path to the `.sln` file of the solution to be analyzed.
  - **--output, -o:** Path for CSV output. The tool will create a CSV file with the given filename, and save a list of each encountered smell diagnostic (that was not hidden).  If a path is not given, the information will be displayed in the command console.
  - **--method_output, -m:** Path for method summary. The tool will create a CSV file with the given filename, and save a list of each method affected by at least one smell, detailing the amount of each smell encountered in it.
  - **--method_list_output, -l:** Path for method list. The tool will create a CSV file with the given filename, and save a list of each test method in the solution.
  - **--config, -c:** Path for a JSON configuration file. This configuration lets a developer define the smells' severities and define global configuration values.
  - **--ignore_default_config, -i:** Flag for ignoring the configuration values defined in the project in favour of the ones set in the JSON configuration file. Without a JSON configuration file, the analyzers use their default values. 


The JSON configuration file expected syntax is as follows (all fields are optional):
```json
{
    "dotnet_diagnostic.MysteryGuest.IgnoredFiles": "file1, file2, etc",
    "dotnet_diagnostic.UnknownTest.CustomAssertions": "methodname1, methodname2, etc",
    "severity":
    {
        "UnknownTest": "silent",
        "MysteryGuest": "error",
        ...
    }
}
```
The setting names are the `.editorconfig` ones. The `severity` values are `error`, `warning`, `suggestion` and `silent` (the smell is then counted as hidden). As in an `.editorconfig`, the setting names, the smell names and the severity values are not case sensitive.
