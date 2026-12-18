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

        // An ignored file exempts the reads of that file only, not the other reads of the test (MG-04).
        [TestMethod]
        public Task OnlyTheReadOfTheIgnoredFileIsExempt() =>
            VerifyWithOptionsAsync(Smell, Source("TwoReads.cs"), IgnoredFilesOption,
                Diag(Smell, At(13, 25, 13, 62), "TestMethod"));

        // A literal that is not the path of the read (here one in an assertion) does not exempt it.
        [TestMethod]
        public Task LiteralInAnAssertionDoesNotExempt() =>
            VerifyWithOptionsAsync(Smell, Source("LiteralInAssertion.cs"), IgnoredFilesOption,
                Diag(Smell, At(12, 24, 12, 61), "TestMethod"));

        // Neither does one in an attribute of the method.
        [TestMethod]
        public Task LiteralInAnAttributeDoesNotExempt() =>
            VerifyWithOptionsAsync(Smell, Source("LiteralInAttribute.cs"), IgnoredFilesOption,
                Diag(Smell, At(12, 24, 12, 61), "TestMethod"));

        // The path can be put together in several steps: a variable assigned after its declaration, or held by a FileInfo.
        [TestMethod]
        public Task IgnoredFileThroughAnAssignment() =>
            VerifyWithOptionsAsync(Smell, Source("IgnoredThroughAssignment.cs"), IgnoredFilesOption);

        [TestMethod]
        public Task IgnoredFileThroughAFileInfo() =>
            VerifyWithOptionsAsync(Smell, Source("IgnoredThroughFileInfo.cs"), IgnoredFilesOption);

        // The names are compared without regard to case, as Windows does (MG-05).
        [TestMethod]
        public Task IgnoredFilesAreMatchedWithoutRegardToCase() =>
            VerifyWithOptionsAsync(Smell, Source("ShouldIgnoreVar.cs"), "dotnet_diagnostic.MysteryGuest.IgnoredFiles = C:\\TMP\\FAKE.LOG");

        private const string IgnoredFilesWithEmptyEntryOption = "dotnet_diagnostic.MysteryGuest.IgnoredFiles = x.log,";

        // An empty entry in IgnoredFiles (a trailing comma, or a blank value) is skipped: the empty string is contained in every string
        // literal, so it must not make every literal an ignored file. Here "C:\tmp\fake.log" is not ignored, so the read is reported.
        [TestMethod]
        public Task EmptyIgnoredFilesEntryDoesNotIgnoreEveryLiteral() =>
            VerifyWithOptionsAsync(Smell, Source("EmptyIgnoredFilesEntry.cs"), IgnoredFilesWithEmptyEntryOption,
                Diag(Smell, At(13, 24, 13, 46), "TestMethod"));
    }
}
