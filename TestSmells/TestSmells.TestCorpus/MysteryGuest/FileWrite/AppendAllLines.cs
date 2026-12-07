using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_AppendAllLines
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            string[] lines = { "foo", "bar" };
            File.AppendAllLines(path, lines);
            var data = File.ReadAllLines(path);

            Assert.IsNotNull(data);
        }
    }
}