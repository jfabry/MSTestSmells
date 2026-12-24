using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.IgnoredTest
{
    [TestClass]
    public class IgnoredTestUnitTests
    {
        private const string Smell = "IgnoredTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SimpleIgnoredTest() =>
            VerifyAsync(Smell, Source("SimpleIgnoredTest.cs"),
                Diag(Smell, At(11, 10, 11, 16), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListFirst() =>
            VerifyAsync(Smell, Source("IgnoredTestInListFirst.cs"),
                Diag(Smell, At(10, 10, 10, 16), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListLast() =>
            VerifyAsync(Smell, Source("IgnoredTestInListLast.cs"),
                Diag(Smell, At(10, 22, 10, 28), "TestMethod1"));

        [TestMethod]
        public Task IgnoredTestInListMiddle() =>
            VerifyAsync(Smell, Source("IgnoredTestInListMiddle.cs"),
                Diag(Smell, At(10, 22, 10, 28), "TestMethod1"));

        [TestMethod]
        public Task NotIgnoredTest() =>
            VerifyAsync(Smell, Source("NotIgnoredTest.cs"));

        // The [Ignore] is on a test method of an abstract base class without [TestClass]. MSTest runs (here: skips) it in the derived
        // [TestClass], so it is reported like any other (see EmptyTestUnitTests for the rules about base classes).
        [TestMethod]
        public Task IgnoredTestInAbstractBaseClass() =>
            VerifyAsync(Smell, Source("AbstractBase.cs"),
                Diag(Smell, At(8, 10, 8, 16), "TestMethod1"));

        // An [Ignore] on the class ignores all its tests (IG-01): one diagnostic for each test, at the attribute of the class. The
        // empty method Helper is not a test.
        [TestMethod]
        public Task IgnoredClassReportsEachTest() =>
            VerifyAsync(Smell, Source("ClassIgnored.cs"),
                Diag(Smell, At(5, 17, 5, 23), "TestMethod1"),
                Diag(Smell, At(5, 17, 5, 23), "TestMethod2"));

        // Both the class and a method are [Ignore]d: each attribute is reported for the test it ignores.
        [TestMethod]
        public Task IgnoredClassAndIgnoredMethodAreBothReported() =>
            VerifyAsync(Smell, Source("ClassAndMethodIgnored.cs"),
                Diag(Smell, At(5, 17, 5, 23), "TestMethod1"),
                Diag(Smell, At(5, 17, 5, 23), "TestMethod2"),
                Diag(Smell, At(8, 22, 8, 28), "TestMethod1"));

        // MSTest 3.1.1 skips the tests of a class whose base class is [Ignore]d too (checked by running them: the tests of the base class
        // and the ones of the derived class), so the attribute on the base class is reported for the tests of both classes.
        [TestMethod]
        public Task IgnoredBaseClassReportsTheTestsOfBothClasses() =>
            VerifyAsync(Smell, Source("IgnoredBaseClass.cs"),
                Diag(Smell, At(5, 6, 5, 12), "BaseTest"),
                Diag(Smell, At(5, 6, 5, 12), "OwnTest"));

        // An [Ignore] on the derived [TestClass] also ignores the tests that it inherits (and that are declared in its base class).
        [TestMethod]
        public Task IgnoredDerivedClassReportsTheInheritedTests() =>
            VerifyAsync(Smell, Source("IgnoredDerivedClass.cs"),
                Diag(Smell, At(14, 17, 14, 23), "BaseTest"),
                Diag(Smell, At(14, 17, 14, 23), "OwnTest"));

        // MSTest never runs the tests of a concrete class without [TestClass] (nothing derives from it), so its [Ignore] does not ignore
        // anything.
        [TestMethod]
        public Task IgnoredClassThatIsNotATestClassIsNotReported() =>
            VerifyAsync(Smell, Source("IgnoredClassNotATestClass.cs"));


        // [Ignore] on a [DataTestMethod] (it is a test method like any other), on the method and on the class
        [TestMethod]
        public Task IgnoredDataTestMethod() =>
            VerifyAsync(Smell, Source("DataTestMethod.cs"),
                Diag(Smell, At(10, 10, 10, 16), "TestMethod1"),
                Diag(Smell, At(18, 6, 18, 12), "TestMethod1"));

        // An [Ignore] on a base class in another project of the solution is in a file that the diagnostic cannot point at, so it is not
        // reported, like one in a DLL. The [Ignore] on the method is. (This used to crash the analyzer.)
        [TestMethod]
        public Task IgnoredBaseClassInAnotherProject() =>
            VerifyWithLibraryAsync(Smell, Source("ClassWithABaseInALibrary.cs"), Source("BaseInALibrary.cs"),
                Diag(Smell, At(8, 10, 8, 16), "IgnoredHere"));
    }
}
