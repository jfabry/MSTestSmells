using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileRead_ReadAllBytesAsync
    {
        [TestMethod]
        public async void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            var data = await File.ReadAllBytesAsync(path);

            Assert.IsNotNull(data);
        }
    }
}