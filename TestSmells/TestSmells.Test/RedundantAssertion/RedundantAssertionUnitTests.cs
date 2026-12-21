using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.RedundantAssertion
{
    [TestClass]
    public class RedundantAssertionUnitTests
    {
        private const string Smell = "RedundantAssertion";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SameIdentifier() =>
            VerifyAsync(Smell, Source("SameIdentifier.cs"),
                Diag(Smell, At(13, 13, 13, 34), "TestMethod1", "AreEqual", "identical arguments"));

        [TestMethod]
        public Task Different() =>
            VerifyAsync(Smell, Source("Different.cs"));

        [TestMethod]
        public Task SameButWithComments() =>
            VerifyAsync(Smell, Source("SameButWithComments.cs"),
                Diag(Smell, At(13, 13, 13, 44), "TestMethod1", "AreEqual", "identical arguments"));

        // A call is not an object compared with itself: `a.ToArray()` makes a new array each time, and AreEqual compares arrays by
        // reference. Only expressions without side effects are redundant (RA-01), see ExpressionsWithoutSideEffectsAreRedundant.
        [TestMethod]
        public Task CallsOfTheSameMethodAreNotRedundant() =>
            VerifyAsync(Smell, Source("SameMethod.cs"));

        [TestMethod]
        public Task Contains() =>
            VerifyAsync(Smell, Source("Contains.cs"),
                Diag(Smell, At(13, 13, 13, 40), "TestMethod1", "Contains", "identical arguments"));


        [TestMethod]
        public Task IsSubsetOf() =>
            VerifyAsync(Smell, Source("IsSubsetOf.cs"),
                Diag(Smell, At(13, 13, 13, 46), "TestMethod1", "IsSubsetOf", "identical arguments"));

        // The other comparisons that pass, each with the same variable twice: the ones of CollectionAssert and StringAssert, AreSame, the
        // overloads with a delta or ignoreCase and with a message. TestMethod2 has none that is redundant (equal in value but not the same
        // argument, calls, `++`, a new Guid). The ones that fail with the same value twice (AreNotEqual and the like) are ObviousFail's.
        [TestMethod]
        public Task EveryComparisonIsChecked() =>
            VerifyAsync(Smell, Source("Comparisons.cs"),
                Diag(Smell, At(17, 13, 17, 49), "TestMethod1", "AreEquivalent", "identical arguments"),
                Diag(Smell, At(18, 13, 18, 44), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(19, 13, 19, 42), "TestMethod1", "StartsWith", "identical arguments"),
                Diag(Smell, At(20, 13, 20, 40), "TestMethod1", "EndsWith", "identical arguments"),
                Diag(Smell, At(21, 13, 21, 33), "TestMethod1", "AreSame", "identical arguments"),
                Diag(Smell, At(22, 13, 22, 43), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(23, 13, 23, 40), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(24, 13, 24, 39), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(25, 13, 25, 45), "TestMethod1", "AreEqual", "identical arguments"));

        // As in DuplicateAssert: arguments that differ only in the body of a block lambda run different code, so they are not redundant.
        [TestMethod]
        public Task ArgumentsWithDifferentBlockLambdasAreNotRedundant() =>
            VerifyAsync(Smell, Source("BlockLambdas.cs"));


        // What can be the same object on both sides, with nothing evaluated twice: variables, fields (`field` is `this.field`), constants
        // (`1` is `2 - 1`), operators, array elements, `typeof`; parentheses do not matter. An implicit and an explicit conversion are the same (`x`, `(object)x`):
        // the values of the arguments are compared, not the way they are written (RA-02).
        [TestMethod]
        public Task ExpressionsWithoutSideEffectsAreRedundant() =>
            VerifyAsync(Smell, Source("SideEffectFree.cs"),
                Diag(Smell, At(17, 13, 17, 47), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(18, 13, 18, 42), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(19, 13, 19, 42), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(20, 13, 20, 48), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(21, 13, 21, 54), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(22, 13, 22, 58), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(23, 13, 23, 38), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(24, 13, 24, 46), "TestMethod1", "IsSubsetOf", "identical arguments"),
                Diag(Smell, At(25, 13, 25, 46), "TestMethod1", "AreEqual", "identical arguments"));

        // Two evaluations are not the same object, or a test of what they do: an object creation (`new Pt(1, 2)` twice is the value
        // equality test), `Guid.NewGuid()`, a factory, `i++`, a property or indexer (a getter can run any code: `Singleton.Instance`
        // twice is the test that it is always the same one), an interpolated string (RA-01).
        [TestMethod]
        public Task CallsCreationsAndPropertiesAreNotRedundant() =>
            VerifyAsync(Smell, Source("NotSideEffectFree.cs"));

        // An assertion that can only pass: a constant condition (also a constant expression or a const), under `bool?` too, and a
        // constant null for IsNull (RA-03). A condition or a value that is not a constant is not.
        [TestMethod]
        public Task ConstantsThatAlwaysPassAreRedundant() =>
            VerifyAsync(Smell, Source("Tautologies.cs"),
                Diag(Smell, At(16, 13, 16, 32), "TestMethod1", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(17, 13, 17, 34), "TestMethod1", "IsFalse", "a constant that always passes"),
                Diag(Smell, At(18, 13, 18, 33), "TestMethod1", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(19, 13, 19, 34), "TestMethod1", "IsFalse", "a constant that always passes"),
                Diag(Smell, At(20, 13, 20, 35), "TestMethod1", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(21, 13, 21, 39), "TestMethod1", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(22, 13, 22, 50), "TestMethod1", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(23, 13, 23, 32), "TestMethod1", "IsNull", "a constant that always passes"),
                Diag(Smell, At(24, 13, 24, 40), "TestMethod1", "IsNull", "a constant that always passes"),
                Diag(Smell, At(25, 13, 25, 43), "TestMethod1", "IsNull", "a constant that always passes"));

        // What is not redundant for certain is not reported (the fix removes the assertion, so a failing one would pass): AreSame of a
        // value type fails (ObviousFail's), and it is AreNotSame that passes, because each argument is boxed into a new object; a Nullable and an
        // unconstrained type parameter can be either; a null fails the StringAssert methods and CollectionAssert.IsSubsetOf; and a NaN or a
        // negative delta makes AreEqual fail. TestMethod1 has the ones that pass (also with a delta that is not negative, for values that
        // are no NaN), TestMethod2 the ones that are left out.
        [TestMethod]
        public Task AssertionsThatCanFailAreNotRedundant() =>
            VerifyAsync(Smell, Source("BoxedNullsAndDeltas.cs"),
                Diag(Smell, At(15, 13, 15, 36), "TestMethod1", "AreNotSame", "identical arguments"),
                Diag(Smell, At(16, 13, 16, 36), "TestMethod1", "AreNotSame", "identical arguments"),
                Diag(Smell, At(17, 13, 17, 56), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(18, 13, 18, 50), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(19, 13, 19, 55), "TestMethod1", "AreEquivalent", "identical arguments"),
                Diag(Smell, At(20, 13, 20, 41), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(21, 13, 21, 46), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(22, 13, 22, 38), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(23, 13, 23, 46), "TestMethod1", "AreEqual", "identical arguments"),
                Diag(Smell, At(24, 51, 24, 74), "TestMethod1", "AreNotSame", "identical arguments"));

        // A constant that makes the assertion fail is ObviousFail's, not this smell's, and IsNotNull is not looked at.
        [TestMethod]
        public Task ConstantsThatFailAreNotRedundant() =>
            VerifyAsync(Smell, Source("FailingConstants.cs"));

        // The values are compared, not the argument names: "expected: x, actual: x" is as redundant as "x, x" (the names used to take
        // part in the comparison, so named arguments hid the redundancy).
        [TestMethod]
        public Task NamedArgumentsAreComparedByTheirValues() =>
            VerifyAsync(Smell, Source("NamedArguments.cs"),
                Diag(Smell, At(12, 13, 12, 52), "TestMethod1", "AreEqual", "identical arguments"));


        // The same, in a lambda, in a local function, through `using static` and after an `await`.
        [TestMethod]
        public Task AssertionsInLambdasLocalFunctionsUsingStaticAndAsync() =>
            VerifyAsync(Smell, Source("Shapes.cs"),
                Diag(Smell, At(15, 34, 15, 55), "InALambdaAndALocalFunction", "AreEqual", "identical arguments"),
                Diag(Smell, At(16, 28, 16, 47), "InALambdaAndALocalFunction", "IsTrue", "a constant that always passes"),
                Diag(Smell, At(25, 13, 25, 27), "UsingStatic", "AreEqual", "identical arguments"),
                Diag(Smell, At(33, 13, 33, 34), "AfterAnAwait", "AreEqual", "identical arguments"));
    }
}
