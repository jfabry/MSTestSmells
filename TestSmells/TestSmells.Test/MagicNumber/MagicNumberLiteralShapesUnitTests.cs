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

        // Bug: only NumericLiteralExpression, optionally under one cast, is recognized. -1 is a unary minus applied to a literal.
        // Expected: a negative number is a magic number like a positive one.
        [TestMethod, TestCategory("KnownBug")]
        public Task NegativeNumberIsReported() =>
            VerifyAsync(Smell, Source("Negative.cs"),
                Diag(Smell, At(12, 29, 12, 31), "AreEqual", "-1"));

        // Bug: only one cast around the literal is looked through.
        [TestMethod, TestCategory("KnownBug")]
        public Task LiteralUnderTwoCastsIsReported() =>
            VerifyAsync(Smell, Source("TwoCasts.cs"),
                Diag(Smell, At(12, 29, 12, 41), "AreEqual", "(long)(int)5"));

        // Bug: a parenthesized literal is not recognized (the argument's syntax is then the inner expression, not an ArgumentSyntax).
        // Assumption: it is reported on the whole argument as written, including the parentheses.
        [TestMethod, TestCategory("KnownBug")]
        public Task ParenthesizedNumberIsReported() =>
            VerifyAsync(Smell, Source("Parenthesized.cs"),
                Diag(Smell, At(12, 29, 12, 32), "AreEqual", "(5)"));
    }
}
