using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;
using MagicNumberCodeFix = TestSmells.MagicNumber.MagicNumberCodeFixProvider;

namespace TestSmells.Test.MagicNumber
{
    [TestClass]
    public class MagicNumberCodefixUnitTests
    {
        private const string Smell = "MagicNumber";

        private static string FixSource(string file) => Corpus.ReadFix(Smell, file);

        /*
         * Tests are named by the type of value given to the assertion method
         * L means the value is a literal
         * For example, IntLInt means the assertion method is given an integer literal value,
         * then an integer value (in a variable)
         *
         * Types that don't have a literal suffix are cast inside the method (Ex: Assert.AreEqual((byte)1, b)
         */

        [TestMethod]
        public Task CodefixIntLInt() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("IntLInt.cs"), FixSource("IntLIntFixed.cs"),
                Diag(Smell, At(12, 29, 12, 30), "AreEqual", "1"));

        [TestMethod]
        public Task CodefixIntIntL() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("IntIntL.cs"), FixSource("IntIntLFixed.cs"),
                Diag(Smell, At(12, 32, 12, 33), "AreEqual", "2"));

        [TestMethod]
        public Task CodefixFloatLFloat() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("FloatLFloat.cs"), FixSource("FloatLFloatFixed.cs"),
                Diag(Smell, At(12, 29, 12, 31), "AreEqual", "1f"));

        [TestMethod]
        public Task CodefixIntLCastInt() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("IntLCastInt.cs"), FixSource("IntLCastIntFixed.cs"),
                Diag(Smell, At(12, 29, 12, 35), "AreEqual", "(int)1"));

        // The constant takes the whole expression.
        [TestMethod]
        public Task CodefixConstantExpression() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("ConstantExpression.cs"), FixSource("ConstantExpressionFixed.cs"),
                Diag(Smell, At(12, 29, 12, 34), "AreEqual", "5 * 2"));

        // The argument keeps its name (written out of order, a positional argument after it would not compile) and the report is
        // on the expression, not on the argument.
        [TestMethod]
        public Task CodefixNamedArgument() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("NamedArgument.cs"), FixSource("NamedArgumentFixed.cs"),
                Diag(Smell, At(12, 50, 12, 51), "AreEqual", "1"));
    }
}
