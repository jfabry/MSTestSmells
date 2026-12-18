using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_StreamWrite_StreamWriter
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            using (var writer = new StreamWriter(path))
            {
                writer.Write("1324");
            }
            var data = File.ReadAllText(path);
            Assert.IsNotNull(data);
        }
    }
}
