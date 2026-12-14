using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using EmptyTestCodeFix = TestSmells.EmptyTest.EmptyTestCodeFixProvider;

namespace TestSmells.Test.EmptyTest
{
    [TestClass]
    public class EmptyTestUnitTests
    {
        private const string Smell = "EmptyTest";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task EmptyTestReported() =>
            VerifyAsync(Smell, Source("Emptytest.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        [TestMethod]
        public Task EmptyTestWithCommentReported() =>
            VerifyAsync(Smell, Source("EmptyTestWithComments.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        [TestMethod]
        public Task NotEmptyTestNotReported() =>
            VerifyAsync(Smell, Source("TestNotEmpty.cs"));

        // A test whose body is an expression (`=> ...`) has no block, but it does something, so it is not empty.
        [TestMethod]
        public Task ExpressionBodiedTestNotReported() =>
            VerifyAsync(Smell, Source("TestNotEmptyExpressionBody.cs"));

        [TestMethod]
        public Task EmptyMethodNotTestMethodNotReported() =>
            VerifyAsync(Smell, Source("NotTestMethod.cs"));

        [TestMethod]
        public Task EmptyTestNotTestClassNotReported() =>
            VerifyAsync(Smell, Source("EmptyTestNotTestClass.cs"));

        // MSTest runs the test methods of a base class in each [TestClass] that derives from it, whether or not the base class has
        // [TestClass] itself, so they are analyzed, at the method in the base class (only the class that declares a method used to
        // be looked at, so these were skipped). EmptyTest is the probe, but every smell uses the same check (TestMethodFinder).
        // The empty Helper method in the abstract base is not a test method and is not reported.
        [TestMethod]
        public Task EmptyTestInAbstractBaseClass() =>
            VerifyAsync(Smell, Source("BaseClassAbstract.cs"),
                Diag(Smell, At(10, 21, 10, 34), "InheritedTest"));

        [TestMethod]
        public Task EmptyTestInConcreteBaseClass() =>
            VerifyAsync(Smell, Source("BaseClassConcrete.cs"),
                Diag(Smell, At(10, 21, 10, 34), "InheritedTest"));

        // The method is declared in BaseClassGeneric_Base<T>; the [TestClass] derives from BaseClassGeneric_Base<int>.
        [TestMethod]
        public Task EmptyTestInGenericBaseClass() =>
            VerifyAsync(Smell, Source("BaseClassGeneric.cs"),
                Diag(Smell, At(10, 21, 10, 34), "InheritedTest"));

        // An abstract class that no [TestClass] of the compilation derives from (for instance a base class shared from another
        // project) is analyzed too: it can only be used through a subclass. A concrete class like that is not (see above).
        [TestMethod]
        public Task EmptyTestInAbstractClassWithoutSubclass() =>
            VerifyAsync(Smell, Source("BaseClassAbstractAlone.cs"),
                Diag(Smell, At(10, 21, 10, 31), "SharedTest"));

        [TestMethod]
        public Task EmptyTestFixed() =>
            VerifyFixAsync<EmptyTestCodeFix>(Smell, Source("Emptytest.cs"), FixSource("EmptytestFixed.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        [TestMethod]
        public Task EmptyTestWithCommentFixed() =>
            VerifyFixAsync<EmptyTestCodeFix>(Smell, Source("EmptyTestWithComments.cs"), FixSource("EmptyTestWithCommentsFixed.cs"),
                Diag(Smell, At(9, 21, 9, 32), "TestMethod1"));

        // A [DataTestMethod] is a test method like a [TestMethod] (the attribute used to have to be exactly TestMethodAttribute, so
        // these tests were not analyzed at all). EmptyTest is the probe, but every smell uses the same check.
        [TestMethod]
        public Task DataTestMethodIsATestMethod() =>
            VerifyAsync(Smell, Source("DataTestMethod.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1"));
    }
}
