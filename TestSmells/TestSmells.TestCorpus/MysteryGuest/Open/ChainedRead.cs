using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Open_ChainedRead
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            var buffer = new byte[10];
            var data = File.OpenRead(path).Read(buffer, 0, 10);

            Assert.IsNotNull(data);
        }
    }
}
