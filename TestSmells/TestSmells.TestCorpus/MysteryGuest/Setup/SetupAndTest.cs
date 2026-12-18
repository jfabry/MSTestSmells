using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Setup_SetupAndTest
    {
        private string data;

        [TestInitialize]
        public void Init()
        {
            data = File.ReadAllText(@"C:\tmp\fake.log");
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var other = File.ReadAllText(@"C:\tmp\other.log");
            Assert.AreEqual(data, other);
        }
    }
}