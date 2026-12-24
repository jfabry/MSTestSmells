using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MagicNumber
{
    /// <summary>
    /// The shapes a number can take in an assertion's argument (negative, cast, parenthesized), as opposed to the type matrix of
    /// <see cref="MagicNumberAreEqualUnitTests"/>.
    /// </summary>
    [TestClass]
    public class MagicNumberLiteralShapesUnitTests
    {
        private const string Smell = "MagicNumber";

        private static string Source(string file) => Corpus.Read(Smell, "LiteralShapes", file);

        // A negative number is a magic number like a positive one. -1 is a unary minus applied to a literal, so the literal is looked
        // for under the minus (only a bare literal, optionally under one cast, used to be recognized).
        [TestMethod]
        public Task NegativeNumberIsReported() =>
            VerifyAsync(Smell, Source("Negative.cs"),
                Diag(Smell, At(12, 29, 12, 31), "AreEqual", "-1"));

        // Any number of casts around the literal is looked through (it used to be one).
        [TestMethod]
        public Task LiteralUnderTwoCastsIsReported() =>
            VerifyAsync(Smell, Source("TwoCasts.cs"),
                Diag(Smell, At(12, 29, 12, 41), "AreEqual", "(long)(int)5"));

        // A parenthesized literal is recognized, and reported on the whole argument as written, including the parentheses.
        [TestMethod]
        public Task ParenthesizedNumberIsReported() =>
            VerifyAsync(Smell, Source("Parenthesized.cs"),
                Diag(Smell, At(12, 29, 12, 32), "AreEqual", "(5)"));

        // An expression made of numeric literals only is as magic as the literal (MN-01): arithmetic, bitwise and shift operators,
        // also under parentheses and `checked`.
        [TestMethod]
        public Task ConstantExpressionOfLiteralsIsReported() =>
            VerifyAsync(Smell, Source("ConstantExpressions.cs"),
                Diag(Smell, At(15, 29, 15, 34), "AreEqual", "5 * 2"),
                Diag(Smell, At(16, 29, 16, 31), "AreEqual", "~5"),
                Diag(Smell, At(17, 29, 17, 37), "AreEqual", "-(2 + 3)"),
                Diag(Smell, At(18, 29, 18, 43), "AreEqual", "checked(5 * 2)"),
                Diag(Smell, At(19, 36, 19, 42), "AreEqual", "1 << 3"));

        // The literal of the smallest int is not a numeric literal for the compiler: it makes the constant of the minus and the literal
        // together, so there is no literal under the minus to look for.
        [TestMethod]
        public Task MinValueLiteralIsReported() =>
            VerifyAsync(Smell, Source("MinValue.cs"),
                Diag(Smell, At(12, 29, 12, 40), "AreEqual", "-2147483648"));

        // A name or another expression in it makes it something else than a bare number: a constant, `sizeof`, a member such as
        // int.MaxValue, a variable.
        [TestMethod]
        public Task ExpressionWithSomethingBesidesLiteralsIsNotReported() =>
            VerifyAsync(Smell, Source("NotOnlyLiterals.cs"));

        // Strings, comparisons and characters are not numbers, also when they are constant expressions of literals.
        [TestMethod]
        public Task ConstantExpressionThatIsNotANumberIsNotReported() =>
            VerifyAsync(Smell, Source("NotNumbers.cs"));

        // For a named argument the report is on the expression, without the name, and so is the text in the message (MN-03), wherever
        // the argument is written.
        [TestMethod]
        public Task NamedArgumentIsReportedWithoutItsName() =>
            VerifyAsync(Smell, Source("NamedArguments.cs"),
                Diag(Smell, At(12, 39, 12, 40), "AreEqual", "5"),
                Diag(Smell, At(13, 50, 13, 51), "AreEqual", "5"));

        // The text in the message is on one line, also when the expression is written over several (a line break would split the row
        // of the CLI report): `5 *` and `2` on two lines make `5 * 2`.
        [TestMethod]
        public Task MultiLineExpressionGivesAOneLineMessage() =>
            VerifyAsync(Smell, Source("MultiLine.cs"),
                Diag(Smell, At(12, 29, 13, 18), "AreEqual", "5 * 2"));


        // The number in an assertion in a lambda, in a local function, through `using static` and after an `await`.
        [TestMethod]
        public Task NumbersInLambdasLocalFunctionsUsingStaticAndAsync() =>
            VerifyAsync(Smell, Source("Shapes.cs"),
                Diag(Smell, At(15, 50, 15, 51), "AreEqual", "5"),
                Diag(Smell, At(16, 47, 16, 48), "AreNotEqual", "6"),
                Diag(Smell, At(25, 22, 25, 23), "AreEqual", "5"),
                Diag(Smell, At(33, 29, 33, 30), "AreEqual", "5"));

        // A number that a condition of IsTrue or IsFalse compares with is reported like an argument of AreEqual (CR-18). Numbers that
        // are calculated with, used as an index or given to another method are not, nor are the arguments of the message.
        [TestMethod]
        public Task NumbersComparedInAConditionAreReported() =>
            VerifyAsync(Smell, Source("Conditions.cs"),
                Diag(Smell, At(15, 32, 15, 33), "IsTrue", "1"),
                Diag(Smell, At(16, 28, 16, 29), "IsFalse", "2"),
                Diag(Smell, At(17, 31, 17, 32), "IsTrue", "3"),
                Diag(Smell, At(17, 43, 17, 44), "IsTrue", "4"),
                Diag(Smell, At(18, 32, 18, 34), "IsTrue", "-5"),
                Diag(Smell, At(18, 41, 18, 46), "IsTrue", "6 * 2"),
                Diag(Smell, At(19, 32, 19, 33), "IsTrue", "7"),
                Diag(Smell, At(19, 39, 19, 40), "IsTrue", "8"),
                Diag(Smell, At(19, 49, 19, 50), "IsTrue", "9"),
                Diag(Smell, At(20, 41, 20, 43), "IsTrue", "10"),
                Diag(Smell, At(20, 55, 20, 57), "IsTrue", "11"),
                Diag(Smell, At(21, 37, 21, 39), "IsTrue", "12"),
                Diag(Smell, At(22, 56, 22, 58), "IsTrue", "13"));

        // The tolerance of AreEqual and AreNotEqual, and the element of CollectionAssert.Contains and DoesNotContain.
        [TestMethod]
        public Task DeltaAndElementAreReported() =>
            VerifyAsync(Smell, Source("DeltaAndElement.cs"),
                Diag(Smell, At(14, 35, 14, 38), "AreEqual", "0.5"),
                Diag(Smell, At(15, 49, 15, 53), "AreNotEqual", "0.25"),
                Diag(Smell, At(16, 44, 16, 46), "Contains", "42"),
                Diag(Smell, At(17, 59, 17, 61), "DoesNotContain", "43"));

        // Zero, of any numeric type and however written, is not a magic number.
        [TestMethod]
        public Task ZeroIsNotAMagicNumber() =>
            VerifyAsync(Smell, Source("Zero.cs"));
    }
}