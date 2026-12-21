using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace TestSmells.Test
{
    /// <summary>
    /// Tests of <see cref="Corpus"/>, the helper that reads the corpus files: it must refuse a path that is spelled differently from the one on disk,
    /// which the file system of Windows would accept (an early test read <c>Cleantest.cs</c> for the file <c>CleanTest.cs</c>, and would have failed on Linux).
    /// </summary>
    [TestClass]
    public class CorpusUnitTests
    {
        [TestMethod]
        public void AFileIsReadWithItsExactName()
        {
            StringAssert.Contains(Corpus.Read("ExceptionHandling", "CleanTest.cs"), "class", "a file of the corpus");
            StringAssert.Contains(Corpus.ReadFix("EmptyTest", "EmptytestFixed.cs"), "class", "a file of the fixes corpus");
        }

        [TestMethod]
        public void AFileNameInAnotherCaseIsRefused()
        {
            var exception = Assert.ThrowsException<FileNotFoundException>(() => Corpus.Read("ExceptionHandling", "Cleantest.cs"), "the corpus");
            StringAssert.Contains(exception.Message, "differs in case", "the message");
            Assert.ThrowsException<FileNotFoundException>(() => Corpus.ReadFix("EmptyTest", "emptytestfixed.cs"), "the fixes corpus");
        }

        [TestMethod]
        public void AFolderNameInAnotherCaseIsRefused()
        {
            Assert.ThrowsException<FileNotFoundException>(() => Corpus.Read("exceptionhandling", "CleanTest.cs"), "the smell folder");
            StringAssert.Contains(Corpus.Read("AssertionRoulette", "Assert", "AreEqual", "DoubleAssertDoubleMessage.cs"), "class", "the right case");
            Assert.ThrowsException<FileNotFoundException>(() => Corpus.Read("AssertionRoulette", "assert", "AreEqual", "DoubleAssertDoubleMessage.cs"), "a folder inside it");
            Assert.ThrowsException<FileNotFoundException>(() => Corpus.Read("AssertionRoulette", "Assert", "Areequal", "DoubleAssertDoubleMessage.cs"), "the last folder");
        }

        [TestMethod]
        public void AFileThatDoesNotExistIsRefused()
        {
            Assert.ThrowsException<FileNotFoundException>(() => Corpus.Read("ExceptionHandling", "NoSuchFile.cs"), "a missing file");
        }
    }
}