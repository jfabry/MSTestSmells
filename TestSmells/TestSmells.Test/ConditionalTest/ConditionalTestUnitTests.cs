using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.ConditionalTest
{
    [TestClass]
    public class ConditionalTestUnitTests
    {
        private const string Smell = "ConditionalTest";

        private static string Source(string file) => Corpus.Read(Smell, file);

        [TestMethod]
        public Task SimpleIf() =>
            VerifyAsync(Smell, Source("SimpleIf.cs"),
                Diag(Smell, At(14, 13, 17, 14), "TestMethod1", "conditional"));

        [TestMethod]
        public Task Do() =>
            VerifyAsync(Smell, Source("Do.cs"),
                Diag(Smell, At(14, 13, 17, 35), "TestMethod1", "loop"));

        [TestMethod]
        public Task For() =>
            VerifyAsync(Smell, Source("For.cs"),
                Diag(Smell, At(14, 13, 17, 14), "TestMethod1", "loop"));

        [TestMethod]
        public Task Foreach() =>
            VerifyAsync(Smell, Source("Foreach.cs"));

        [TestMethod]
        public Task IfElse() =>
            VerifyAsync(Smell, Source("IfElse.cs"),
                Diag(Smell, At(14, 13, 21, 14), "TestMethod1", "conditional"));

        [TestMethod]
        public Task Switch() =>
            VerifyAsync(Smell, Source("Switch.cs"),
                Diag(Smell, At(15, 13, 26, 14), "TestMethod1", "switch"));

        [TestMethod]
        public Task TernaryIf() =>
            VerifyAsync(Smell, Source("TernaryIf.cs"),
                Diag(Smell, At(14, 20, 14, 39), "TestMethod1", "conditional"));

        [TestMethod]
        public Task While() =>
            VerifyAsync(Smell, Source("While.cs"),
                Diag(Smell, At(14, 13, 17, 14), "TestMethod1", "loop"));
    }
}
