using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Open_UsingStreamReader
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\tmp\fake.log";
            using (var reader = new StreamReader(path))
            {
                var data = reader.ReadToEnd();
                Assert.IsNotNull(data);
            }
        }
    }
}
