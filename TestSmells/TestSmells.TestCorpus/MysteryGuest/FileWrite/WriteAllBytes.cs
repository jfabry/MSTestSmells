using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_WriteAllBytes
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            byte[] bytes = { 1, 1, 1, 2, 3 };
            File.WriteAllBytes(path, bytes);
            var data = File.ReadAllBytes(path);
            Assert.IsNotNull(data);
        }
    }
}