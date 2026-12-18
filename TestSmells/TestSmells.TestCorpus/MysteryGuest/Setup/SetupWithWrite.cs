using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Setup_SetupWithWrite
    {
        private string data;

        [TestInitialize]
        public void Init()
        {
            var path = @"C:\tmp\fake.log";
            File.WriteAllText(path, "1324");
            data = File.ReadAllText(path);
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            Assert.IsNotNull(data);
        }
    }
}