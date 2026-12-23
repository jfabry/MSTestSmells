using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.EagerTest
{
    [TestClass]
    public class EagerTestUnitTests
    {
        private const string Smell = "EagerTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        // In every diagnostic below: the primary location is the test method's name; the additional locations are the
        // test method's name again, then each assertion.

        [TestMethod]
        public Task SimpleEagerTest() =>
            VerifyAsync(Smell, Source("SimpleEagerTest.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(15, 13, 15, 41))  // 1st assert
                    .WithAdditionalLocation(At(16, 13, 16, 39))); // 2nd assert

        [TestMethod]
        public Task SimpleEagerTestButSystemMethods() =>
            VerifyAsync(Smell, Source("SimpleEagerTestSystem.cs"));

        [TestMethod]
        public Task LocalVarEagerTest() =>
            VerifyAsync(Smell, Source("LocalVarEagerTest.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(18, 13, 18, 31))  // 1st assert
                    .WithAdditionalLocation(At(19, 13, 19, 31))); // 2nd assert

        [TestMethod]
        public Task NoSmellTwoAssertsSameMethod() =>
            VerifyAsync(Smell, Source("TwoAssertsSameMethod.cs"));

        [TestMethod]
        public Task NoSmellTwoAssertsSameMethodLocalVar() =>
            VerifyAsync(Smell, Source("TwoAssertsSameMethodLocalVar.cs"));

        [TestMethod]
        public Task NoSmellTwoMethodsSameAssert() =>
            VerifyAsync(Smell, Source("TwoMethodsSameAssert.cs"));

        [TestMethod]
        public Task VarDeclarationWithoutValue() =>
            VerifyAsync(Smell, Source("VarDeclarationWithoutValue.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Contains, Equals")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(20, 13, 20, 31))  // 1st assert
                    .WithAdditionalLocation(At(21, 13, 21, 31))); // 2nd assert


        // Calls into System are ignored whichever assembly defines them: List<T>.Contains (System.Collections) and Enumerable.Any
        // (System.Linq) are not methods under test (the check used to cover only the assembly that defines System.Exception).
        [TestMethod]
        public Task CallsIntoOtherSystemAssembliesAreIgnored() =>
            VerifyAsync(Smell, Source("SystemMethodsOtherAssemblies.cs"));

        // The implicit Add call of a collection initializer is not a method called by the test: only the explicit call, Count, is a
        // method under test. The collection type is the corpus's own so that this does not depend on how System types are treated.
        [TestMethod]
        public Task CollectionInitializerAddIsNotACalledMethod() =>
            VerifyAsync(Smell, Source("CollectionInitializer.cs"));

        // Two instantiations of one generic method, Get<int> and Get<string>, are one method under test, not two (so no Eager Test).
        [TestMethod]
        public Task InstantiationsOfOneGenericMethodAreOneMethod() =>
            VerifyAsync(Smell, Source("GenericInstantiations.cs"));

        // Only the outermost call is the method under test: in c.Build().IsValid() the call Build() just makes the object that
        // IsValid() is called on, so a test that checks IsValid() twice checks one method.
        [TestMethod]
        public Task ChainIsOneMethod() =>
            VerifyAsync(Smell, Source("Chain.cs"));

        // Likewise a call that is an argument of another one (Make(2) in c.Add(Make(2), 3)) only prepares it.
        [TestMethod]
        public Task CallInAnArgumentIsNotAMethodUnderTest() =>
            VerifyAsync(Smell, Source("CallInArgument.cs"));

        // With two different outermost calls the smell is real, and the message names those two, not Build or Make.
        [TestMethod]
        public Task OnlyTheOutermostCallsAreNamed() =>
            VerifyAsync(Smell, Source("OutermostCallsOnly.cs"),
                Diag(Smell, At(11, 21, 11, 32), "TestMethod1", "IsValid, Add")
                    .WithAdditionalLocation(At(11, 21, 11, 32))  // method name
                    .WithAdditionalLocation(At(15, 13, 15, 47))  // 1st assert
                    .WithAdditionalLocation(At(16, 13, 16, 52))); // 2nd assert

        // The same through a local: in var o = c.Build(); Assert.IsTrue(o.IsValid()); the local is only what IsValid() is called on
        // (TestMethod1, no diagnostic). But the value of a local that is checked, as in r.Size after var r = c.Run(), is the result of
        // the call that set it, so Run is a method under test (TestMethod2).
        [TestMethod]
        public Task CallBehindALocalReceiverIsNotAMethodUnderTest() =>
            VerifyAsync(Smell, Source("ChainThroughLocal.cs"),
                Diag(Smell, At(21, 21, 21, 32), "TestMethod2", "Run, Check")
                    .WithAdditionalLocation(At(21, 21, 21, 32))  // method name
                    .WithAdditionalLocation(At(26, 13, 26, 39))  // 1st assert
                    .WithAdditionalLocation(At(27, 13, 27, 37))); // 2nd assert

        // System methods are never the method under test, but a call inside one still is: Check in the lambda given to All(), and
        // Run at the start of the chain Run().ToString().Length.
        [TestMethod]
        public Task CallsInsideSystemMethodsAreStillSeen() =>
            VerifyAsync(Smell, Source("SystemCallsAreTransparent.cs"),
                Diag(Smell, At(13, 21, 13, 32), "TestMethod1", "Check, Run")
                    .WithAdditionalLocation(At(13, 21, 13, 32))  // method name
                    .WithAdditionalLocation(At(18, 13, 18, 54))  // 1st assert
                    .WithAdditionalLocation(At(19, 13, 19, 58))); // 2nd assert

        // Add(int, int) and Add(double, double) are one method under test; the message names it once.
        [TestMethod]
        public Task OverloadsOfOneMethodAreOneMethod() =>
            VerifyAsync(Smell, Source("OverloadsOfOneMethod.cs"),
                Diag(Smell, At(20, 21, 20, 32), "TestMethod2", "Add, Mul")
                    .WithAdditionalLocation(At(20, 21, 20, 32))  // method name
                    .WithAdditionalLocation(At(24, 13, 24, 44))  // 1st assert
                    .WithAdditionalLocation(At(25, 13, 25, 50))  // 2nd assert
                    .WithAdditionalLocation(At(26, 13, 26, 44))); // 3rd assert

        // The value goes through two locals: var r = c.Run(); var s = r + 1; Assert.AreEqual(2, s).
        [TestMethod]
        public Task ValueReachedThroughTwoLocalsIsFollowed() =>
            VerifyAsync(Smell, Source("TwoHops.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Run, Check")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(17, 13, 17, 34))  // 1st assert
                    .WithAdditionalLocation(At(18, 13, 18, 37))); // 2nd assert

        // x += c.Run() sets x as well.
        [TestMethod]
        public Task CompoundAssignmentIsFollowed() =>
            VerifyAsync(Smell, Source("CompoundAssignment.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Run, Check")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(17, 13, 17, 34))  // 1st assert
                    .WithAdditionalLocation(At(18, 13, 18, 37))); // 2nd assert

        // var (a, _) = c.Pair() sets a; c.TryGet(out var n) sets n.
        [TestMethod]
        public Task DeconstructionAndOutArgumentsAreFollowed() =>
            VerifyAsync(Smell, Source("DeconstructionAndOut.cs"),
                Diag(Smell, At(10, 21, 10, 32), "TestMethod1", "Pair, Check")
                    .WithAdditionalLocation(At(10, 21, 10, 32))  // method name
                    .WithAdditionalLocation(At(16, 13, 16, 34))  // 1st assert
                    .WithAdditionalLocation(At(17, 13, 17, 37)), // 2nd assert
                Diag(Smell, At(22, 21, 22, 32), "TestMethod2", "TryGet, Check")
                    .WithAdditionalLocation(At(22, 21, 22, 32))  // method name
                    .WithAdditionalLocation(At(28, 13, 28, 34))  // 1st assert
                    .WithAdditionalLocation(At(29, 13, 29, 37))); // 2nd assert

        // The call under test of ThrowsException is the one in its action argument: Parse and Format are two methods (TestMethod1),
        // Parse twice is one (TestMethod2, no diagnostic), and the action can be a method group (TestMethod3). ThrowsException itself
        // is not a method under test when the exception it returns is checked (TestMethod4, no diagnostic).
        [TestMethod]
        public Task ThrowsExceptionActionIsFollowed() =>
            VerifyAsync(Smell, Source("ThrowsExceptionAction.cs"),
                Diag(Smell, At(11, 21, 11, 32), "TestMethod1", "Parse, Format")
                    .WithAdditionalLocation(At(11, 21, 11, 32))  // method name
                    .WithAdditionalLocation(At(15, 13, 15, 75))  // 1st assert
                    .WithAdditionalLocation(At(16, 13, 16, 73)), // 2nd assert
                Diag(Smell, At(31, 21, 31, 32), "TestMethod3", "Boom1, Boom2")
                    .WithAdditionalLocation(At(31, 21, 31, 32))  // method name
                    .WithAdditionalLocation(At(35, 13, 35, 63))  // 1st assert
                    .WithAdditionalLocation(At(36, 13, 36, 61))); // 2nd assert


        // Only what is assigned before an assertion counts for it: r = c.Mul(1, 2) after the last assertion is not checked
        // (TestMethod1, no diagnostic); before the second one it is (TestMethod2).
        [TestMethod]
        public Task AssignmentAfterTheAssertionIsNotConsidered() =>
            VerifyAsync(Smell, Source("ReassignedAfterAssertion.cs"),
                Diag(Smell, At(22, 21, 22, 32), "TestMethod2", "Run, Mul")
                    .WithAdditionalLocation(At(22, 21, 22, 32))  // method name
                    .WithAdditionalLocation(At(27, 13, 27, 34))  // 1st assert
                    .WithAdditionalLocation(At(29, 13, 29, 34))); // 2nd assert

        // IsSubsetOf and IsNotSubsetOf count, and both their arguments are checked values: the subset or the superset can be the
        // result. One subset assertion is still one (OneSubsetAssertion), and a helper of the test class on one side does not count
        // (HelperOnTheOtherSide).
        [TestMethod]
        public Task SubsetAssertionsCount() =>
            VerifyAsync(Smell, Source("SubsetAssertions.cs"),
                Diag(Smell, At(13, 21, 13, 40), "TwoSubsetAssertions", "Search, Recent")
                    .WithAdditionalLocation(At(13, 21, 13, 40))  // method name
                    .WithAdditionalLocation(At(17, 13, 17, 60))  // 1st assert
                    .WithAdditionalLocation(At(18, 13, 18, 60)), // 2nd assert
                Diag(Smell, At(23, 21, 23, 44), "SubsetAndOtherAssertion", "Search, Count")
                    .WithAdditionalLocation(At(23, 21, 23, 44))
                    .WithAdditionalLocation(At(27, 13, 27, 61))
                    .WithAdditionalLocation(At(28, 13, 28, 42)));

        // A helper of the test is not a method under test: a method of the test class or of its base classes, a local function, also
        // as a method group. It is looked through to what is passed to it, but not into its body.
        [TestMethod]
        public Task HelpersOfTheTestAreLookedThrough() =>
            VerifyAsync(Smell, Source("TestClassHelpers.cs"),
                Diag(Smell, At(27, 21, 27, 52), "HelperAroundTheMethodsUnderTest", "Add, Subtract")
                    .WithAdditionalLocation(At(27, 21, 27, 52))  // method name
                    .WithAdditionalLocation(At(31, 13, 31, 54))  // 1st assert
                    .WithAdditionalLocation(At(32, 13, 32, 59))); // 2nd assert

        // Assert.Fail checks nothing, so a test with one other assertion is not looked at, even if that one assertion has two methods in it.
        [TestMethod]
        public Task FailIsNotAnAssertionToCount() =>
            VerifyAsync(Smell, Source("FailDoesNotCount.cs"));


        // The same in a lambda and a local function, through `using static`, and after an `await` (Task.Delay is a System method, so it does not count).
        [TestMethod]
        public Task AssertionsInLambdasLocalFunctionsUsingStaticAndAsync() =>
            VerifyAsync(Smell, Source("Shapes.cs"),
                Diag(Smell, At(12, 21, 12, 47), "InALambdaAndALocalFunction", "Next, Total")
                    .WithAdditionalLocation(At(12, 21, 12, 47))  // method name
                    .WithAdditionalLocation(At(15, 34, 15, 68))  // 1st assert, in the lambda
                    .WithAdditionalLocation(At(16, 28, 16, 63)), // 2nd assert, in the local function
                Diag(Smell, At(22, 21, 22, 32), "UsingStatic", "Next, Total")
                    .WithAdditionalLocation(At(22, 21, 22, 32))
                    .WithAdditionalLocation(At(25, 13, 25, 40))
                    .WithAdditionalLocation(At(26, 13, 26, 41)),
                Diag(Smell, At(30, 27, 30, 39), "AfterAnAwait", "Next, Total")
                    .WithAdditionalLocation(At(30, 27, 30, 39))
                    .WithAdditionalLocation(At(34, 13, 34, 47))
                    .WithAdditionalLocation(At(35, 13, 35, 48)));
    }
}
