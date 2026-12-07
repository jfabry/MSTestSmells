using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_AppendAllTextAsync
    {
        [TestMethod]
        public async void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            await File.AppendAllTextAsync(path, "foo");
            var data = File.ReadAllLines(path);

            Assert.IsNotNull(data);
        }
    }
}