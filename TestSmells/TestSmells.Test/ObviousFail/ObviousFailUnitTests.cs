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
                Diag(Smell, At(38, 13, 38, 50), "Assert.IsTrue(false, \"no parameters\")"));
    }
}
