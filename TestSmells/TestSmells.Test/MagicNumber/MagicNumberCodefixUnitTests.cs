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

        // The constant is named after what the number is compared with (the other argument, the other side, the property of a
        // pattern), without a leading "Get", "actual" or "_"; after the parameter alone when there is no such name (CR-20).
        [TestMethod]
        public Task CodefixNames() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("Names.cs"), FixSource("NamesFixed.cs"),
                Diag(Smell, At(13, 29, 13, 30), "AreEqual", "3"),
                Diag(Smell, At(14, 29, 14, 30), "AreEqual", "2"),
                Diag(Smell, At(15, 29, 15, 30), "AreEqual", "3"),
                Diag(Smell, At(16, 32, 16, 33), "AreNotEqual", "7"),
                Diag(Smell, At(17, 46, 17, 47), "IsTrue", "4"),
                Diag(Smell, At(18, 47, 18, 48), "IsTrue", "5"),
                Diag(Smell, At(19, 29, 19, 30), "AreEqual", "8"),
                Diag(Smell, At(19, 32, 19, 33), "AreEqual", "9"),
                Diag(Smell, At(20, 29, 20, 30), "AreEqual", "6"));

        // Each number of a condition gets its own constant, with a name that the method does not use yet, also with "fix all".
        [TestMethod]
        public Task CodefixConditions() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("Conditions.cs"), FixSource("ConditionsFixed.cs"),
                Diag(Smell, At(13, 31, 13, 32), "IsTrue", "1"),
                Diag(Smell, At(13, 40, 13, 42), "IsTrue", "10"),
                Diag(Smell, At(14, 37, 14, 38), "IsFalse", "7"));

        [TestMethod]
        public Task CodefixDeltaAndElement() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("DeltaAndElement.cs"), FixSource("DeltaAndElementFixed.cs"),
                Diag(Smell, At(13, 35, 13, 38), "AreEqual", "0.5"),
                Diag(Smell, At(14, 44, 14, 45), "Contains", "1"));

        // The constant goes before the statement that is in a block, here the `if`.
        [TestMethod]
        public Task CodefixUnbracedIf() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("UnbracedIf.cs"), FixSource("UnbracedIfFixed.cs"),
                Diag(Smell, At(12, 40, 12, 41), "AreEqual", "2"));

        // An expression-bodied method has no place for a constant: no fix is offered.
        [TestMethod]
        public Task NoFixInAnExpressionBodiedMethod() =>
            VerifyFixAsync<MagicNumberCodeFix>(Smell, FixSource("ExpressionBodied.cs"), FixSource("ExpressionBodied.cs"),
                Diag(Smell, At(9, 53, 9, 54), "AreEqual", "1"));
    }
}
