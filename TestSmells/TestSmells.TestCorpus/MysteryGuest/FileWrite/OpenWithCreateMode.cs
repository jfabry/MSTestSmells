using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_OpenWithCreateMode
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            File.Open(path, FileMode.Create);
            var data = File.ReadAllBytes(path);
            Assert.IsNotNull(data);
        }
    }
}
