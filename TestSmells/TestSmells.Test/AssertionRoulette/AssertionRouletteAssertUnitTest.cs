using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.AssertionRoulette
{
    [TestClass]
    public class AssertionRouletteAssertUnitTests
    {
        private const string Smell = "AssertionRoulette";

        private static string Source(string folder, string file) => Corpus.Read(Smell, "Assert", folder, file);

        [TestMethod]
        public Task AreEqualSingleAssertOneMessageWithOneParam() =>
            VerifyAsync(Smell, Source("AreEqual", "MessageParamExtra.cs"),
                Diag(Smell, At(16, 13, 16, 34), "AreEqual"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleMessageParams() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleMessageParams.cs"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleNoMessageParamsFirst() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleNoMessageParamsFirst.cs"),
                Diag(Smell, At(13, 13, 13, 39), "AreEqual"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleNoMessageParamsSecond() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleNoMessageParamsSecond.cs"),
                Diag(Smell, At(17, 13, 17, 39), "AreEqual"));

        [TestMethod]
        public Task AreEqualSingleAssertDoubleMessageParams() =>
            VerifyAsync(Smell, Source("AreEqual", "SingleAssertDoubleMessageParams.cs"));

        [TestMethod]
        public Task AreEqualSingleAssertDoubleMessage() =>
            VerifyAsync(Smell, Source("AreEqual", "SingleAssertDoubleMessage.cs"));

        [TestMethod]
        public Task AreEqualSingleAssertDouble() =>
            VerifyAsync(Smell, Source("AreEqual", "SingleAssertDouble.cs"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleNoMessageFirst() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleNoMessageFirst.cs"),
                Diag(Smell, At(13, 13, 13, 39), "AreEqual"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleNoMessageSecond() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleNoMessageSecond.cs"),
                Diag(Smell, At(17, 13, 17, 39), "AreEqual"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleNoMessageBoth() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleNoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 39), "AreEqual"),
                Diag(Smell, At(17, 13, 17, 39), "AreEqual"));

        [TestMethod]
        public Task AreEqualDoubleAssertDoubleMessage() =>
            VerifyAsync(Smell, Source("AreEqual", "DoubleAssertDoubleMessage.cs"));

        [TestMethod]
        public Task AreNotEqualWithMessage() =>
            VerifyAsync(Smell, Source("AreNotEqual", "MessageBoth.cs"));

        [TestMethod]
        public Task AreNotEqualWithoutMessage() =>
            VerifyAsync(Smell, Source("AreNotEqual", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 42), "AreNotEqual"),
                Diag(Smell, At(17, 13, 17, 42), "AreNotEqual"));

        [TestMethod]
        public Task AreSameWithMessage() =>
            VerifyAsync(Smell, Source("AreSame", "MessageBoth.cs"));

        [TestMethod]
        public Task AreSameWithoutMessage() =>
            VerifyAsync(Smell, Source("AreSame", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 33), "AreSame"),
                Diag(Smell, At(17, 13, 17, 33), "AreSame"));

        [TestMethod]
        public Task AreNotSameWithMessage() =>
            VerifyAsync(Smell, Source("AreNotSame", "MessageBoth.cs"));

        [TestMethod]
        public Task AreNotSameWithoutMessage() =>
            VerifyAsync(Smell, Source("AreNotSame", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 36), "AreNotSame"),
                Diag(Smell, At(17, 13, 17, 36), "AreNotSame"));

        [TestMethod]
        public Task FailWithMessage() =>
            VerifyAsync(Smell, Source("Fail", "MessageBoth.cs"));

        [TestMethod]
        public Task FailWithoutMessage() =>
            VerifyAsync(Smell, Source("Fail", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 26), "Fail"),
                Diag(Smell, At(15, 13, 15, 26), "Fail"));

        [TestMethod]
        public Task InconclusiveWithMessage() =>
            VerifyAsync(Smell, Source("Inconclusive", "MessageBoth.cs"));

        [TestMethod]
        public Task InconclusiveWithoutMessage() =>
            VerifyAsync(Smell, Source("Inconclusive", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 34), "Inconclusive"),
                Diag(Smell, At(15, 13, 15, 34), "Inconclusive"));

        [TestMethod]
        public Task IsFalseWithMessage() =>
            VerifyAsync(Smell, Source("IsFalse", "MessageBoth.cs"));

        [TestMethod]
        public Task IsFalseWithoutMessage() =>
            VerifyAsync(Smell, Source("IsFalse", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 30), "IsFalse"),
                Diag(Smell, At(15, 13, 15, 30), "IsFalse"));

        [TestMethod]
        public Task IsInstanceOfTypeWithMessage() =>
            VerifyAsync(Smell, Source("IsInstanceOfType", "MessageBoth.cs"));

        [TestMethod]
        public Task IsInstanceOfTypeWithoutMessage() =>
            VerifyAsync(Smell, Source("IsInstanceOfType", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 52), "IsInstanceOfType"),
                Diag(Smell, At(15, 13, 15, 52), "IsInstanceOfType"));

        [TestMethod]
        public Task IsNotInstanceOfTypeWithMessage() =>
            VerifyAsync(Smell, Source("IsNotInstanceOfType", "MessageBoth.cs"));

        [TestMethod]
        public Task IsNotInstanceOfTypeWithoutMessage() =>
            VerifyAsync(Smell, Source("IsNotInstanceOfType", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 55), "IsNotInstanceOfType"),
                Diag(Smell, At(15, 13, 15, 55), "IsNotInstanceOfType"));

        [TestMethod]
        public Task IsNotNullWithMessage() =>
            VerifyAsync(Smell, Source("IsNotNull", "MessageBoth.cs"));

        [TestMethod]
        public Task IsNotNullWithoutMessage() =>
            VerifyAsync(Smell, Source("IsNotNull", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 32), "IsNotNull"),
                Diag(Smell, At(15, 13, 15, 32), "IsNotNull"));

        [TestMethod]
        public Task IsNullWithMessage() =>
            VerifyAsync(Smell, Source("IsNull", "MessageBoth.cs"));

        [TestMethod]
        public Task IsNullWithoutMessage() =>
            VerifyAsync(Smell, Source("IsNull", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 29), "IsNull"),
                Diag(Smell, At(15, 13, 15, 29), "IsNull"));

        [TestMethod]
        public Task IsTrueWithMessage() =>
            VerifyAsync(Smell, Source("IsTrue", "MessageBoth.cs"));

        [TestMethod]
        public Task IsTrueWithoutMessage() =>
            VerifyAsync(Smell, Source("IsTrue", "NoMessageBoth.cs"),
                Diag(Smell, At(12, 13, 12, 29), "IsTrue"),
                Diag(Smell, At(15, 13, 15, 29), "IsTrue"));

        [TestMethod]
        public Task ThrowsExceptionWithMessage() =>
            VerifyAsync(Smell, Source("ThrowsException", "MessageBoth.cs"));

        [TestMethod]
        public Task ThrowsExceptionWithoutMessage() =>
            VerifyAsync(Smell, Source("ThrowsException", "NoMessageBoth.cs"),
                Diag(Smell, At(13, 13, 13, 74), "ThrowsException"),
                Diag(Smell, At(16, 13, 16, 74), "ThrowsException"));

        [TestMethod]
        public Task ThrowsExceptionAsyncWithMessage() =>
            VerifyAsync(Smell, Source("ThrowsExceptionAsync", "MessageBoth.cs"));

        [TestMethod]
        public Task ThrowsExceptionAsyncWithoutMessage() =>
            VerifyAsync(Smell, Source("ThrowsExceptionAsync", "NoMessageBoth.cs"),
                Diag(Smell, At(26, 13, 26, 76), "ThrowsExceptionAsync"),
                Diag(Smell, At(29, 13, 29, 76), "ThrowsExceptionAsync"));

        [TestMethod]
        public Task AssertInsideIf() =>
            VerifyAsync(Smell, Source("EdgeCases", "AssertsInNestedBlocks.cs"),
                Diag(Smell, At(16, 17, 16, 43), "AreEqual"),
                Diag(Smell, At(23, 17, 23, 43), "AreEqual"));

        // An assertion with a dynamic argument is bound at run time, so there is no telling whether it takes a message: it counts
        // towards the number of assertions (the first method reports the assertion before it) but is never reported itself (the
        // second method has two of them and nothing is reported).
        [TestMethod]
        public Task DynamicAssertionCountsButIsNotReported() =>
            VerifyAsync(Smell, Source("EdgeCases", "DynamicAssertion.cs"),
                Diag(Smell, At(15, 13, 15, 34), "AreEqual"));

        // A message that is a constant empty or null string, or only white space, explains nothing: it counts as no message.
        [TestMethod]
        public Task EmptyMessagesAreNoMessage() =>
            VerifyAsync(Smell, Source("EmptyMessage", "EmptyMessages.cs"),
                Diag(Smell, At(15, 13, 15, 33), "IsTrue"),
                Diag(Smell, At(16, 13, 16, 35), "IsTrue"),
                Diag(Smell, At(17, 13, 17, 43), "IsTrue"),
                Diag(Smell, At(18, 13, 18, 35), "IsTrue"),
                Diag(Smell, At(19, 13, 19, 37), "IsTrue"),
                Diag(Smell, At(20, 13, 20, 36), "IsTrue"),
                Diag(Smell, At(21, 13, 21, 53), "IsTrue"));

        // Anything that is not such a constant counts as a message, also when its value is only known at run time.
        [TestMethod]
        public Task OtherMessagesAreMessages() =>
            VerifyAsync(Smell, Source("EmptyMessage", "RealMessages.cs"));

        [TestMethod]
        public Task NamedArgumentsWithoutMessage() =>
            VerifyAsync(Smell, Source("NamedArguments", "NoMessageNamed.cs"),
                Diag(Smell, At(15, 13, 15, 52), "AreEqual"),
                Diag(Smell, At(16, 13, 16, 100), "Contains"),
                Diag(Smell, At(17, 13, 17, 56), "IsTrue"));


        // The same assertions in a lambda, in a local function, through `using static` and after an `await`: each test has two without a message.
        [TestMethod]
        public Task AssertionsInLambdasLocalFunctionsUsingStaticAndAsync() =>
            VerifyAsync(Smell, Source("EdgeCases", "Shapes.cs"),
                Diag(Smell, At(14, 34, 14, 55), "AreEqual"),
                Diag(Smell, At(15, 28, 15, 49), "AreEqual"),
                Diag(Smell, At(23, 13, 23, 27), "AreEqual"),
                Diag(Smell, At(24, 13, 24, 25), "IsTrue"),
                Diag(Smell, At(31, 13, 31, 34), "AreEqual"),
                Diag(Smell, At(32, 13, 32, 34), "AreEqual"));
    }
}
