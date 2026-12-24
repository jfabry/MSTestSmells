using Microsoft.CodeAnalysis.Testing;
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

        // Setup is also the constructor without parameters, and a constructor that it calls, and [ClassInitialize] methods, of a
        // base class only with BeforeEachDerivedClass. Not a field initializer, nor a constructor that nothing calls. The compiler
        // errors are the TestContext of the [ClassInitialize] signatures, which this compilation does not have (see
        // MysteryGuestSetupUnitTests.ClassInitialize).
        [TestMethod]
        public Task ConstructorsAndClassInitializeAreSetup() =>
            VerifyAsync(Smell, Source("ConstructorAndClassInitialize.cs"),
                Diag(Smell, At(18, 13, 18, 31), "_mailer", "TestMethod1"),
                Diag(Smell, At(31, 13, 31, 35), "_database", "TestMethod1"),
                Diag(Smell, At(61, 13, 61, 25), "_name", "TestMethod1"),
                Diag(Smell, At(67, 13, 67, 27), "_each", "TestMethod1"),
                DiagnosticResult.CompilerError("CS0246").WithSpan(28, 34, 28, 45).WithArguments("TestContext"),
                DiagnosticResult.CompilerError("CS0246").WithSpan(48, 38, 48, 49).WithArguments("TestContext"),
                DiagnosticResult.CompilerError("CS0246").WithSpan(65, 38, 65, 49).WithArguments("TestContext"));

        // Keeping the TestContext that MSTest hands over is not setup; a type with that name in another namespace is a fixture
        // member like any other. The compilation of the tests has no TestContext (see above), so the source declares a stand-in.
        [TestMethod]
        public Task AStoredTestContextIsNotSetup() =>
            VerifyAsync(Smell, @"using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.VisualStudio.TestTools.UnitTesting
{
    public class TestContext { }
}

namespace Database
{
    public class TestContext { }
}

namespace Corpus
{
    [TestClass]
    public class StoredTestContext
    {
        private static TestContext _context;
        private Database.TestContext _database;

        [ClassInitialize]
        public static void Start(TestContext context) => _context = context;

        [TestInitialize]
        public void Setup() => _database = new Database.TestContext();

        [TestMethod]
        public void TestMethod1() => Assert.IsTrue(true);
    }
}
",
                Diag(Smell, At(25, 32, 25, 70), "_database", "TestMethod1"));

        // A method of another class is not followed (the class is not the test class or one of its base classes): a use of an
        // internal or public member through it is not seen, so the member is reported as not used.
        [TestMethod]
        public Task AUseThroughAMethodOfAnotherClassIsNotSeen() =>
            VerifyAsync(Smell, Source("UseThroughAnotherClass.cs"),
                Diag(Smell, At(21, 13, 21, 22), "Value", "TestMethod1"));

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

        // A field that the test uses through a helper method (two levels) or an expression-bodied property is used (GF-01). Only
        // field_num3 is not used.
        [TestMethod]
        public Task FieldUsedThroughHelperIsUsed() =>
            VerifyAsync(Smell, Source("Helper.cs"),
                Diag(Smell, At(17, 13, 17, 27), "field_num3", "TestMethod1"));

        // Dependency injection (GF-01): _sut is built from _mock, so a test that uses _sut uses _mock too. It does not go the other way:
        // TestMethod2 uses _mock and not _sut.
        [TestMethod]
        public Task FieldReadToSetUpAnotherFieldIsUsedWithIt() =>
            VerifyAsync(Smell, Source("DependencyOnAnotherField.cs"),
                Diag(Smell, At(28, 13, 28, 27), "field_num1", "TestMethod1"),
                Diag(Smell, At(27, 13, 27, 74), "_sut", "TestMethod2"),
                Diag(Smell, At(28, 13, 28, 27), "field_num1", "TestMethod2"));

        // The same when the value is made by a helper that reads the field.
        [TestMethod]
        public Task FieldReadByAHelperToSetUpAnotherFieldIsUsedWithIt() =>
            VerifyAsync(Smell, Source("DependencyThroughHelper.cs"));

        // Setup that is not a plain `field = value` (GF-02): an auto-property, a deconstruction, `??=`, an `out` argument (reported at the
        // argument), `+=`, `++`, and a field of a struct field (reported for the struct field). None of them is used by the test.
        [TestMethod]
        public Task OtherShapesOfSetupAreFixtureFields() =>
            VerifyAsync(Smell, Source("InitShapes.cs"),
                Diag(Smell, At(25, 13, 25, 21), "Prop", "TestMethod1"),
                Diag(Smell, At(26, 13, 26, 30), "_a", "TestMethod1"),
                Diag(Smell, At(26, 13, 26, 30), "_b", "TestMethod1"),
                Diag(Smell, At(27, 13, 27, 23), "_c", "TestMethod1"),
                Diag(Smell, At(28, 31, 28, 37), "_d", "TestMethod1"),
                Diag(Smell, At(29, 13, 29, 20), "_e", "TestMethod1"),
                Diag(Smell, At(30, 13, 30, 17), "_f", "TestMethod1"),
                Diag(Smell, At(31, 13, 31, 21), "_s", "TestMethod1"));

        // Setup in a helper that the [TestInitialize] method calls (GF-02), reported at the assignment in the helper.
        [TestMethod]
        public Task SetupInAHelperCalledFromInitIsSetup() =>
            VerifyAsync(Smell, Source("InitCallsHelper.cs"),
                Diag(Smell, At(20, 13, 20, 27), "field_num2", "TestMethod1"));

        // A local function that the init method calls is a helper like a method: its assignments are setup, at the assignment in it.
        [TestMethod]
        public Task SetupInALocalFunctionCalledFromInitIsSetup() =>
            VerifyAsync(Smell, Source("InitCallsLocalFunction.cs"),
                Diag(Smell, At(17, 17, 17, 31), "field_num2", "TestMethod1"));

        // An assignment in a lambda in the init method does not run with it, so it is not setup (GF-04).
        [TestMethod]
        public Task AssignmentInALambdaInInitIsNotSetup() =>
            VerifyAsync(Smell, Source("LambdaInInit.cs"));

        // `nameof(field)` is not a use of the field (GF-04).
        [TestMethod]
        public Task NameofIsNotAUseOfTheField() =>
            VerifyAsync(Smell, Source("NameofIsNotAUse.cs"),
                Diag(Smell, At(14, 13, 14, 27), "field_num1", "TestMethod1"),
                Diag(Smell, At(15, 13, 15, 27), "field_num2", "TestMethod1"));

        // An [Ignore]d test is not run, so it is not compared with the fixture (GF-04): TestMethod2 is not reported.
        [TestMethod]
        public Task IgnoredTestIsNotComparedWithTheFixture() =>
            VerifyAsync(Smell, Source("IgnoredTest.cs"),
                Diag(Smell, At(15, 13, 15, 27), "field_num2", "TestMethod1"));

        [TestMethod]
        public Task TestsOfAnIgnoredClassAreNotComparedWithTheFixture() =>
            VerifyAsync(Smell, Source("IgnoredClass.cs"));

        // MSTest also skips the tests of a class whose base class is [Ignore]d (checked with MSTest 3.1.1 while doing IgnoredTest).
        [TestMethod]
        public Task TestsOfAClassWithAnIgnoredBaseClassAreNotComparedWithTheFixture() =>
            VerifyAsync(Smell, Source("IgnoredBaseClass.cs"));

        // The [TestInitialize] method is in a base class (GF-03): the tests of the derived [TestClass] are compared with it, and the
        // report is at the assignment in the base class.
        [TestMethod]
        public Task InitInABaseClassIsTheFixtureOfTheDerivedTestClass() =>
            VerifyAsync(Smell, Source("InheritedInit.cs"),
                Diag(Smell, At(14, 13, 14, 27), "field_num2", "TestMethod1"));

        // The base class is a [TestClass] too: its own test and the test of the derived class are both compared with its init method.
        [TestMethod]
        public Task InitInABaseTestClassIsTheFixtureOfBothClasses() =>
            VerifyAsync(Smell, Source("InheritedInitFromTestClass.cs"),
                Diag(Smell, At(15, 13, 15, 27), "field_num2", "BaseTest"),
                Diag(Smell, At(15, 13, 15, 27), "field_num2", "TestMethod1"));

        // The base class is generic: the members are those of the definition, whichever instance the tests use.
        [TestMethod]
        public Task InitAndHelperInAGenericBaseClass() =>
            VerifyAsync(Smell, Source("InheritedGeneric.cs"),
                Diag(Smell, At(14, 13, 14, 27), "field_num2", "TestMethod1"));

        // A helper in the base class that uses an inherited field.
        [TestMethod]
        public Task FieldUsedByAHelperInTheBaseClassIsUsed() =>
            VerifyAsync(Smell, Source("InheritedHelper.cs"),
                Diag(Smell, At(20, 13, 20, 27), "field_num2", "TestMethod1"));

        // The base class is in another project of the solution: its code cannot be read, so what it sets up and uses is not seen. The
        // setup of the test class itself is still analyzed. (This used to crash the analyzer.)
        [TestMethod]
        public Task BaseClassInAnotherProject() =>
            VerifyWithLibraryAsync(Smell, Source("ClassWithABaseInALibrary.cs"), Source("BaseInALibrary.cs"),
                Diag(Smell, At(14, 13, 14, 23), "unused", "TestMethod1"));
    }
}
