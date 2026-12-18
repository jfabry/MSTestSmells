using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_editorconfig_TwoReads
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var data = File.ReadAllText(@"C:\tmp\fake.log");
            var other = File.ReadAllText(@"C:\tmp\other.log");

            Assert.AreEqual(data, other);
        }
    }
}