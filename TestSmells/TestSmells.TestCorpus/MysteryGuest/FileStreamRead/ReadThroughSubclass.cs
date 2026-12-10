using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    public class MysteryGuest_FileStreamRead_ReadThroughSubclass_Stream : FileStream
    {
        public MysteryGuest_FileStreamRead_ReadThroughSubclass_Stream(string path) : base(path, FileMode.Open) { }
    }

    [TestClass]
    public class MysteryGuest_FileStreamRead_ReadThroughSubclass
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            var file = new MysteryGuest_FileStreamRead_ReadThroughSubclass_Stream(path);
            var arr = new byte[file.Length];
            var data = file.Read(arr, 1, 2);

            Assert.IsNotNull(data);
        }
    }
}
