using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_editorconfig_IgnoredThroughAssignment
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            string path;
            path = @"C:\tmp\fake.log";
            var data = File.ReadAllText(path);

            Assert.IsNotNull(data);
        }
    }
}