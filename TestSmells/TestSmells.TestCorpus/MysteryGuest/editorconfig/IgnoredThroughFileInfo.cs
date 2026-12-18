using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_editorconfig_IgnoredThroughFileInfo
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var info = new FileInfo(@"C:\tmp\fake.log");
            var data = info.OpenText();

            Assert.IsNotNull(data);
        }
    }
}