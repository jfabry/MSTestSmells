using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_AppendAllLinesAsync
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public async System.Threading.Tasks.Task TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            string[] lines = { "foo", "bar" };
            await File.AppendAllLinesAsync(path, lines);
            var data = File.ReadAllLines(path);

            Assert.IsNotNull(data);
        }
    }
}