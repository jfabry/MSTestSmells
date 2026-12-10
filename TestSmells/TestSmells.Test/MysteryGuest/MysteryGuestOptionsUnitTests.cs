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
        private const string IgnoredFilesWithEmptyEntryOption = "dotnet_diagnostic.MysteryGuest.IgnoredFiles = x.log,";

        // Bug: "IgnoredFiles = x.log," (a trailing comma, or a blank value) yields the entry "", and every string contains "", so every
        // string literal counts as an ignored file and the read below is no longer reported.
        // Expected: empty entries are skipped, so "C:\tmp\fake.log" is not ignored and the read is reported.
        [TestMethod, TestCategory("KnownBug")]
        public Task EmptyIgnoredFilesEntryDoesNotIgnoreEveryLiteral() =>
            VerifyWithOptionsAsync(Smell, Source("EmptyIgnoredFilesEntry.cs"), IgnoredFilesWithEmptyEntryOption,
                Diag(Smell, At(13, 24, 13, 46), "TestMethod"));
    }
}
