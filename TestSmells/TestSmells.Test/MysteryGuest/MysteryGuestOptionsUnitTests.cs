using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using static TestSmells.Test.SmellVerifier;

namespace TestSmells.Test.MysteryGuest
{
    [TestClass]
    public class MysteryGuestOptionsUnitTests
    {
        private const string Smell = "MysteryGuest";

        private static string Source(string file) => Corpus.Read(Smell, "editorconfig", file);

        private const string IgnoredFilesOption =
            "dotnet_diagnostic.MysteryGuest.IgnoredFiles = C:\\tmp\\fake.log, C:\\tmp\\fakeb.log";

        [TestMethod]
        public Task ShouldIgnoreVar() =>
            VerifyWithOptionsAsync(Smell, Source("ShouldIgnoreVar.cs"), IgnoredFilesOption);

        [TestMethod]
        public Task ShouldIgnoreArgument() =>
            VerifyWithOptionsAsync(Smell, Source("ShouldIgnoreArgument.cs"), IgnoredFilesOption);
    }
}
