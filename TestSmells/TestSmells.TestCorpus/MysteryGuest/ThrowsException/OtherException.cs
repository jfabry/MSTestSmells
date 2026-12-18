using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_ThrowsException_OtherException
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            Assert.ThrowsException<IOException>(() => File.ReadAllText(path));
        }
    }
}
