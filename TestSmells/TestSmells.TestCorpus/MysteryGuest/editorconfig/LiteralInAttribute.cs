using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_editorconfig_LiteralInAttribute
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path"), Description(@"Reads C:\tmp\fake.log")]
        public void TestMethod()
        {
            var data = File.ReadAllText(@"C:\tmp\other.log");

            Assert.IsNotNull(data);
        }
    }
}