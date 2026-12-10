using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.EagerTest
{
    [TestClass]
    public class EagerTestUnitTests
    {
        private const string Smell = "EagerTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        // In every diagnostic below: the primary location is the test method's name; the additional locations are the
        // test method's name again, then each assertion.

        [TestMethod]
        public Task SimpleEagerTest() =>
            VerifyAsync(Smell, Source("SimpleEagerTest.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(15, 13, 15, 41))  // 1st assert
                    .WithAdditionalLocation(At(16, 13, 16, 39))); // 2nd assert

        [TestMethod]
        public Task SimpleEagerTestButSystemMethods() =>
            VerifyAsync(Smell, Source("SimpleEagerTestSystem.cs"));

        [TestMethod]
        public Task LocalVarEagerTest() =>
            VerifyAsync(Smell, Source("LocalVarEagerTest.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(18, 13, 18, 31))  // 1st assert
                    .WithAdditionalLocation(At(19, 13, 19, 31))); // 2nd assert

        [TestMethod]
        public Task NoSmellTwoAssertsSameMethod() =>
            VerifyAsync(Smell, Source("TwoAssertsSameMethod.cs"));

        [TestMethod]
        public Task NoSmellTwoAssertsSameMethodLocalVar() =>
            VerifyAsync(Smell, Source("TwoAssertsSameMethodLocalVar.cs"));

        [TestMethod]
        public Task NoSmellTwoMethodsSameAssert() =>
            VerifyAsync(Smell, Source("TwoMethodsSameAssert.cs"));

        [TestMethod]
        public Task VarDeclarationWithoutValue() =>
            VerifyAsync(Smell, Source("VarDeclarationWithoutValue.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(20, 13, 20, 31))  // 1st assert
                    .WithAdditionalLocation(At(21, 13, 21, 31))); // 2nd assert

        // Bug: only the System namespace of the assembly that defines System.Exception is ignored. List<T>.Contains lives in
        // System.Collections and Enumerable.Any in System.Linq, so they count as two methods under test.
        // Expected: calls into the BCL are ignored whatever assembly it puts them in (CLAUDE.md: "Eager Test ignores System methods").
        [TestMethod, TestCategory("KnownBug")]
        public Task CallsIntoOtherSystemAssembliesAreIgnored() =>
            VerifyAsync(Smell, Source("SystemMethodsOtherAssemblies.cs"));

        // Bug: the implicit Add call of a collection initializer is counted as a method called by the test, next to Count.
        // Expected: only the explicit call, Count, is a method under test. The collection type is the corpus's own so that this does not
        // depend on how System types are treated (see above).
        [TestMethod, TestCategory("KnownBug")]
        public Task CollectionInitializerAddIsNotACalledMethod() =>
            VerifyAsync(Smell, Source("CollectionInitializer.cs"));

        // Bug: the called methods are compared as constructed symbols, so Get<int> and Get<string> count as two methods.
        // Assumption: two instantiations of one generic method are one method under test.
        [TestMethod, TestCategory("KnownBug")]
        public Task InstantiationsOfOneGenericMethodAreOneMethod() =>
            VerifyAsync(Smell, Source("GenericInstantiations.cs"));
    }
}
