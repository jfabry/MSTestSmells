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
    }
}
