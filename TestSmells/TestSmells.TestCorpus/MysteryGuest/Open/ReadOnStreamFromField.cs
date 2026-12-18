using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Open_ReadOnStreamFromField
    {
        private readonly FileStream stream = new FileStream(@"C:\tmp\fake.log", FileMode.Open);
        
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var buffer = new byte[10];
            var data = stream.Read(buffer, 0, 10);

            Assert.IsNotNull(data);
        }
    }
}
