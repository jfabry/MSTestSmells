using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using ObviousFailCodeFix = TestSmells.ObviousFail.ObviousFailCodeFixProvider;

namespace TestSmells.Test.ObviousFail
{
    [TestClass]
    public class ObviousFailUnitTests
    {
        private const string Smell = "ObviousFail";

        private static string Source(string file) => Corpus.Read(Smell, file);
        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        [TestMethod]
        public Task IsTrueFalse() =>
            VerifyAsync(Smell, Source("isTrueFalse.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsTrue(false)"));

        [TestMethod]
        public Task IsFalseTrue() =>
            VerifyAsync(Smell, Source("isFalseTrue.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsFalse(true)"));

        [TestMethod]
        public Task IsFalseTrueFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, Source("isFalseTrue.cs"), FixSource("isFalseTrueFixed.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsFalse(true)"));

        [TestMethod]
        public Task IsTrueFalseFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, Source("isTrueFalse.cs"), FixSource("isTrueFalseFixed.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsTrue(false)"));

        [TestMethod]
        public Task IsFalseTrueCommentFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("isFalseTrueComment.cs"), FixSource("isFalseTrueCommentFixed.cs"),
                Diag(Smell, At(14, 13, 14, 48), "Assert.IsFalse(true, \"Should Fail\")"));

        // A parenthesized condition that is not a literal does not crash the analyzer (a cast to ArgumentSyntax used to throw, which
        // shows up as AD0001) and is not reported.
        [TestMethod]
        public Task ParenthesizedConditionDoesNotCrash() =>
            VerifyAsync(Smell, Source("ParenthesizedCondition.cs"));

        // A parenthesized literal is as obvious a failure as a bare one, so it is reported like Assert.IsTrue(false).
        [TestMethod]
        public Task ParenthesizedFalseLiteralIsReported() =>
            VerifyAsync(Smell, Source("ParenthesizedFalse.cs"),
                Diag(Smell, At(11, 13, 11, 35), "Assert.IsTrue((false))"));

        // The condition is found by its parameter, not by its position: a named argument that is written second is reported too.
        [TestMethod]
        public Task NamedConditionAfterMessageIsReported() =>
            VerifyAsync(Smell, Source("NamedConditionAfterMessage.cs"),
                Diag(Smell, At(11, 13, 11, 58), "Assert.IsFalse(message: \"x\", condition: true)"));

        // A constant expression is as obvious a failure as a literal: a comparison of literals, a negation and a const field are
        // reported. A constant with the value that passes (IsTrue(true), IsFalse(false)) and a condition that is not a constant
        // are not.
        [TestMethod]
        public Task ConstantExpressionsAreReported() =>
            VerifyAsync(Smell, Source("ConstantExpression.cs"),
                Diag(Smell, At(14, 13, 14, 33), "Assert.IsTrue(1 > 2)"),
                Diag(Smell, At(15, 13, 15, 35), "Assert.IsFalse(!false)"),
                Diag(Smell, At(16, 13, 16, 36), "Assert.IsTrue(Disabled)"));

        // The message argument is the text of the invocation on one line (OF-01): the CLI writes the message into a tab-separated row,
        // and a line break would split it. A run of white space between tokens is one space, and a comment is left out.
        [TestMethod]
        public Task MultiLineInvocationGivesAOneLineMessage() =>
            VerifyAsync(Smell, Source("MultiLine.cs"),
                Diag(Smell, At(11, 13, 12, 25), "Assert.IsTrue(false, \"multi\")"),
                Diag(Smell, At(13, 13, 14, 29), "Assert.IsFalse(true, \"commented\")"));

        // The fix of a call written over several lines: the removed condition takes the line comment after its comma with it, and
        // the closing parenthesis is not swallowed by it.
        [TestMethod]
        public Task MultiLineAssertionIsFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, Source("MultiLine.cs"), FixSource("MultiLineFixed.cs"),
                Diag(Smell, At(11, 13, 12, 25), "Assert.IsTrue(false, \"multi\")"),
                Diag(Smell, At(13, 13, 14, 29), "Assert.IsFalse(true, \"commented\")"));

        // A bool? condition: null is neither true nor false, so IsTrue(null) and IsFalse(null) both fail (MSTest 3.1.1), and the
        // compiler does not make a constant of (bool?)false, so the constant under the conversion is what counts (OF-02). A bool?
        // that is not a constant, and one that makes the assertion pass, are not reported.
        [TestMethod]
        public Task NullableConditionsAreReported() =>
            VerifyAsync(Smell, Source("NullableCondition.cs"),
                Diag(Smell, At(12, 13, 12, 32), "Assert.IsTrue(null)"),
                Diag(Smell, At(13, 13, 13, 33), "Assert.IsFalse(null)"),
                Diag(Smell, At(14, 13, 14, 40), "Assert.IsTrue((bool?)false)"),
                Diag(Smell, At(15, 13, 15, 40), "Assert.IsFalse((bool?)true)"));

        // The fix removes the condition argument, not the first one: the condition can be named, and written after the message (OF-05).
        [TestMethod]
        public Task NamedConditionsFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("NamedConditions.cs"), FixSource("NamedConditionsFixed.cs"),
                Diag(Smell, At(11, 13, 11, 62), "Assert.IsTrue(condition: false, message: \"first\")"),
                Diag(Smell, At(12, 13, 12, 63), "Assert.IsFalse(message: \"second\", condition: true)"),
                Diag(Smell, At(13, 13, 13, 51), "Assert.IsTrue(false, message: \"third\")"),
                Diag(Smell, At(14, 13, 14, 99), "Assert.IsTrue(message: \"fourth {0}\", condition: false, parameters: new object[] { 4 })"));

        // An assertion that wants two different values (AreNotEqual, AreNotSame, AreNotEquivalent, IsNotSubsetOf) and is given the same one
        // twice can only fail. It used to be RedundantAssertion's, whose fix removed it, which turned a test that fails into one that
        // passes.
        [TestMethod]
        public Task AreNotEqual() =>
            VerifyAsync(Smell, Source("AreNotEqual.cs"),
                Diag(Smell, At(13, 13, 13, 37), "Assert.AreNotEqual(a, a)"));

        // The same value is a variable, a field (`f` is `this.f`), a constant, named or not, with a delta, `ignoreCase` or a message.
        // TestMethod2 has none that can only fail: other values, a call, a creation, `f++`, a property, a new Guid, and the values of a
        // value type, that AreNotSame boxes into a new object for each argument (so `AreNotSame(i, i)` passes).
        [TestMethod]
        public Task AValueComparedWithItselfByANotAssertionIsReported() =>
            VerifyAsync(Smell, Source("IdenticalArguments.cs"),
                Diag(Smell, At(18, 13, 18, 49), "CollectionAssert.IsNotSubsetOf(a, a)"),
                Diag(Smell, At(19, 13, 19, 52), "CollectionAssert.AreNotEquivalent(a, a)"),
                Diag(Smell, At(20, 13, 20, 47), "CollectionAssert.AreNotEqual(a, a)"),
                Diag(Smell, At(21, 13, 21, 36), "Assert.AreNotSame(o, o)"),
                Diag(Smell, At(22, 13, 22, 36), "Assert.AreNotSame(s, s)"),
                Diag(Smell, At(23, 13, 23, 46), "Assert.AreNotEqual(1.0, 1.0, 0.1)"),
                Diag(Smell, At(24, 13, 24, 43), "Assert.AreNotEqual(s, s, true)"),
                Diag(Smell, At(25, 13, 25, 42), "Assert.AreNotEqual(this.f, f)"),
                Diag(Smell, At(26, 13, 26, 48), "Assert.AreNotEqual(f, f, \"message\")"),
                Diag(Smell, At(27, 13, 27, 58), "Assert.AreNotEqual(notExpected: a, actual: a)"));

        // AreSame of a value of a value type fails (each argument is boxed into a new object), and so does AreNotEqual with a delta that is
        // not negative, for values that are no NaN (a constant). TestMethod2 has the ones that are left out because they can pass: AreSame of
        // a reference, a Nullable or a type parameter without a constraint, and the deltas that are negative, not a constant, or given with
        // a double or a float that can be a NaN.
        [TestMethod]
        public Task AreSameOfAValueTypeAndDeltaOverloadsAreChecked() =>
            VerifyAsync(Smell, Source("BoxedValuesAndDeltas.cs"),
                Diag(Smell, At(15, 13, 15, 33), "Assert.AreSame(i, i)"),
                Diag(Smell, At(16, 13, 16, 33), "Assert.AreSame(1, 1)"),
                Diag(Smell, At(17, 13, 17, 51), "Assert.AreSame(1, 1, \"with a message\")"),
                Diag(Smell, At(18, 13, 18, 44), "Assert.AreNotEqual(1.0, 1.0, 0)"),
                Diag(Smell, At(19, 13, 19, 49), "Assert.AreNotEqual(1.5f, 1.5f, 0.1f)"),
                Diag(Smell, At(20, 13, 20, 41), "Assert.AreNotEqual(l, l, 1L)"),
                Diag(Smell, At(21, 13, 21, 49), "Assert.AreNotEqual(1.5m, 1.5m, 0.1m)"),
                Diag(Smell, At(22, 51, 22, 71), "Assert.AreSame(t, t)"));

        // The fix removes the compared values and whatever else the overload takes but the message and its format arguments, wherever they
        // are written, and a CollectionAssert becomes Assert, which has the Fail.
        [TestMethod]
        public Task NotAssertionsAreFixed() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("NotAssertions.cs"), FixSource("NotAssertionsFixed.cs"),
                Diag(Smell, At(14, 13, 14, 37), "Assert.AreNotEqual(a, a)"),
                Diag(Smell, At(15, 13, 15, 55), "Assert.AreNotEqual(a, a, \"with a message\")"),
                Diag(Smell, At(16, 13, 16, 68), "Assert.AreNotEqual(1.0, 1.0, 0.1, \"{0} and a delta\", 1)"),
                Diag(Smell, At(17, 13, 17, 75), "Assert.AreNotSame(message: \"named\", actual: o, notExpected: o)"),
                Diag(Smell, At(18, 13, 18, 42), "Assert.AreNotEqual<int>(1, 1)"),
                Diag(Smell, At(19, 13, 19, 47), "CollectionAssert.AreNotEqual(a, a)"),
                Diag(Smell, At(20, 13, 20, 63), "CollectionAssert.IsNotSubsetOf(a, a, \"collection\")"),
                Diag(Smell, At(21, 13, 21, 97), "Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert.AreNotEquivalent(a, a)"),
                Diag(Smell, At(22, 13, 22, 42), "Assert.AreSame(1, 1, \"boxed\")"));

        // An Assert that is called through a using static or an alias keeps its receiver.
        [TestMethod]
        public Task NotAssertionsKeepTheirReceiver() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("NotAssertionReceivers.cs"), FixSource("NotAssertionReceiversFixed.cs"),
                Diag(Smell, At(13, 13, 13, 30), "AreNotEqual(o, o)"),
                Diag(Smell, At(14, 13, 14, 44), "Alias.AreNotSame(o, o, \"alias\")"),
                Diag(Smell, At(15, 13, 15, 38), "AreNotEqual<object>(o, o)"));

        // A CollectionAssert has no Fail, and the fix does not write `Assert` where it cannot be sure what that means: for a CollectionAssert
        // that is an alias or a using static, and where Assert is another type. The assertions are reported, and the source stays as it is.
        [TestMethod]
        public Task NoFixWhereAssertCannotBeWritten() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("NotAssertionsWithoutFix.cs"), FixSource("NotAssertionsWithoutFix.cs"),
                Diag(Smell, At(17, 13, 17, 32), "IsNotSubsetOf(a, a)"),
                Diag(Smell, At(18, 13, 18, 46), "CollectionAlias.AreNotEqual(a, a)"),
                Diag(Smell, At(19, 13, 19, 52), "CollectionAssert.AreNotEquivalent(a, a)"));

        // The comment above the assertion stays, and so does the one after it (OF-06: the fix replaced the whole invocation with a new
        // node, which took the leading trivia with it).
        [TestMethod]
        public Task LeadingCommentIsKept() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("LeadingComment.cs"), FixSource("LeadingCommentFixed.cs"),
                Diag(Smell, At(12, 13, 12, 33), "Assert.IsTrue(false)"));

        // The assertion is renamed where it is written: through a using static, an alias or a qualified name, with none of the
        // Assert type imported. The fix used to write Assert.Fail() whatever the code had, which does not compile there (OF-06).
        [TestMethod]
        public Task ReceiverIsKept() =>
            VerifyFixAsync<ObviousFailCodeFix>(Smell, FixSource("ReceiverShapes.cs"), FixSource("ReceiverShapesFixed.cs"),
                Diag(Smell, At(12, 13, 12, 26), "IsTrue(false)"),
                Diag(Smell, At(13, 13, 13, 32), "Alias.IsFalse(true)"),
                Diag(Smell, At(14, 13, 14, 78), "Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(false)"));



        // The assertion in a lambda, in a local function, through `using static` and after an `await`, and the overloads with a message and
        // format arguments (`params`).
        [TestMethod]
        public Task AssertionsInLambdasLocalFunctionsUsingStaticAndAsync() =>
            VerifyAsync(Smell, Source("Shapes.cs"),
                Diag(Smell, At(14, 34, 14, 54), "Assert.IsTrue(false)"),
                Diag(Smell, At(15, 28, 15, 48), "Assert.IsFalse(true)"),
                Diag(Smell, At(23, 13, 23, 26), "IsTrue(false)"),
                Diag(Smell, At(30, 13, 30, 33), "Assert.IsTrue(false)"),
                Diag(Smell, At(37, 13, 37, 54), "Assert.IsFalse(true, \"{0} and {1}\", 5, 6)"),
                Diag(Smell, At(38, 13, 38, 50), "Assert.IsTrue(false, \"no parameters\")"),
                Diag(Smell, At(45, 34, 45, 58), "Assert.AreNotEqual(1, 1)"),
                Diag(Smell, At(46, 28, 46, 55), "Assert.AreNotSame(\"a\", \"a\")"),
                Diag(Smell, At(49, 13, 49, 30), "AreNotEqual(2, 2)"),
                Diag(Smell, At(51, 13, 51, 55), "Assert.AreNotEqual(3, 3, \"after an await\")"));
    }
}
