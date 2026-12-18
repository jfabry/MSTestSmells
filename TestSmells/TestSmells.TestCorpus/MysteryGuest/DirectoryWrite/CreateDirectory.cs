using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_DirectoryWrite_CreateDirectory
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            Directory.CreateDirectory(path);
            var data = Directory.GetFiles(path);
            Assert.IsNotNull(data);
        }
    }
}
