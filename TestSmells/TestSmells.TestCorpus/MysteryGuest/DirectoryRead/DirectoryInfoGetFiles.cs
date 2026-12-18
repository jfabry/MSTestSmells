using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_DirectoryRead_DirectoryInfoGetFiles
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            var data = new DirectoryInfo(path).GetFiles();

            Assert.IsNotNull(data);
        }
    }
}
