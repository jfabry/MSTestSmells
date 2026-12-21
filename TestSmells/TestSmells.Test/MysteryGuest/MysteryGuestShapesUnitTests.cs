using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    [TestClass]
    public class MysteryGuestShapesUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "Shapes", file);

        // A read in a lambda, in a local function or through `using static` is a read of the test method; a write in a lambda exempts the reads of the method.
        [TestMethod]
        public Task LambdasLocalFunctionsAndUsingStatic() =>
            VerifyAsync(Smell, Source("LambdasLocalFunctionsUsingStatic.cs"),
                Diag(Smell, At(13, 39, 13, 85), "InALambda"),
                Diag(Smell, At(20, 36, 20, 82), "InALocalFunction"),
                Diag(Smell, At(27, 30, 27, 61), "UsingStatic"));
    }
}