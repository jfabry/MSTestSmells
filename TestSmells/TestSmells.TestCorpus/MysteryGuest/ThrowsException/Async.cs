using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_ThrowsException_Async
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public async System.Threading.Tasks.Task TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            await Assert.ThrowsExceptionAsync<FileNotFoundException>(async () => await File.ReadAllTextAsync(path));
        }
    }
}
