using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_AppendAllTextAsync
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public async System.Threading.Tasks.Task TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            await File.AppendAllTextAsync(path, "foo");
            var data = File.ReadAllLines(path);

            Assert.IsNotNull(data);
        }
    }
}