using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Setup_ClassInitialize
    {
        private static string data;

        [ClassInitialize]
        public static void Init(TestContext context)
        {
            var path = @"C:\tmp\fake.log";
            data = File.ReadAllText(path);
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            Assert.IsNotNull(data);
        }
    }
}