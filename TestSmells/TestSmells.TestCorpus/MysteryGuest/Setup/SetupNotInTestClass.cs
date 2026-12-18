using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    public class MysteryGuest_Setup_SetupNotInTestClass
    {
        private string data;

        [TestInitialize]
        public void Init()
        {
            var path = @"C:\tmp\fake.log";
            data = File.ReadAllText(path);
        }

        public string Data => data;
    }
}