using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_StreamWrite_FileInfoCreate
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            new FileInfo(path).Create();
            var data = File.ReadAllText(path);
            Assert.IsNotNull(data);
        }
    }
}
