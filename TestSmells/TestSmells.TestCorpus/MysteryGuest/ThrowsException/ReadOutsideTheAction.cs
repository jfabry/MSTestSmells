using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_ThrowsException_ReadOutsideTheAction
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            Assert.ThrowsException<FileNotFoundException>(() => File.ReadAllText(path));
            var data = File.ReadAllText(@"C:\tmp\other.log");
            Assert.IsNotNull(data);
        }
    }
}
