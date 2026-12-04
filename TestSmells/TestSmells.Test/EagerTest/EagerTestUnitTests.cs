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
    }
}
