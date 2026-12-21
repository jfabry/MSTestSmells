using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    // A read in the setup of a test class is a Mystery Guest for all its tests (MG-02): it is reported in the setup method, which is
    // analyzed like a test method (its own writes exempt its reads, the IgnoredFiles setting applies).
    [TestClass]
    public class MysteryGuestSetupUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "Setup", file);

        [TestMethod]
        public Task TestInitialize() =>
            VerifyAsync(Smell, Source("TestInitialize.cs"),
                Diag(Smell, At(15, 20, 15, 42), "Init"));

        // The signature of a [ClassInitialize] method has a TestContext parameter. That type is in an assembly that the NuGet package only
        // offers in its build folder, so the compilation of the test does not have it and the compiler reports it (the corpus project has it).
        [TestMethod]
        public Task ClassInitialize() =>
            VerifyAsync(Smell, Source("ClassInitialize.cs"),
                Diag(Smell, At(15, 20, 15, 42), "Init"),
                DiagnosticResult.CompilerError("CS0246").WithSpan(12, 33, 12, 44).WithArguments("TestContext"));

        [TestMethod]
        public Task SetupWithWrite() =>
            VerifyAsync(Smell, Source("SetupWithWrite.cs"));

        // The base class of a test class is a test class for its setup too; the diagnostic is in the base class.
        [TestMethod]
        public Task SetupInBaseClass() =>
            VerifyAsync(Smell, Source("SetupInBaseClass.cs"),
                Diag(Smell, At(14, 20, 14, 42), "Init"));

        [TestMethod]
        public Task SetupAndTest() =>
            VerifyAsync(Smell, Source("SetupAndTest.cs"),
                Diag(Smell, At(14, 20, 14, 56), "Init"),
                Diag(Smell, At(20, 25, 20, 62), "TestMethod"));

        // A concrete class that is not run as a test class has no setup that runs.
        [TestMethod]
        public Task SetupNotInATestClass() =>
            VerifyAsync(Smell, Source("SetupNotInTestClass.cs"));


        // The override chain. MSTest 3.1.1 runs a setup method through the attribute on the method itself (checked with a throwaway class): an
        // override without [TestInitialize] does not run, and neither does the method it overrides; one with the attribute runs in its place.
        // The analyzer follows that: the base method is a setup (it runs for the classes that do not override it), the override without the
        // attribute is not, and the override with it is.
        [TestMethod]
        public Task OverriddenSetup() =>
            VerifyAsync(Smell, Source("SetupOverridden.cs"),
                Diag(Smell, At(16, 20, 16, 42), "Init"),
                Diag(Smell, At(43, 20, 43, 42), "Init"));
    }
}
