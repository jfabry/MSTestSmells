using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_WriteInHelper
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            Prepare(path);
            var data = File.ReadAllText(path);
            Assert.IsNotNull(data);
        }

        private static void Prepare(string path)
        {
            File.WriteAllText(path, "1324");
        }
    }
}
