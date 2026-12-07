using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileRead_ReadAllTextAsync
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public async System.Threading.Tasks.Task TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            var data = await File.ReadAllTextAsync(path);

            Assert.AreEqual(data, "1324");
        }
    }
}