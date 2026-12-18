using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    public abstract class MysteryGuest_Setup_SetupInBaseClass_Base
    {
        protected string data;

        [TestInitialize]
        public void Init()
        {
            var path = @"C:\tmp\fake.log";
            data = File.ReadAllText(path);
        }
    }

    [TestClass]
    public class MysteryGuest_Setup_SetupInBaseClass : MysteryGuest_Setup_SetupInBaseClass_Base
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            Assert.IsNotNull(data);
        }
    }
}