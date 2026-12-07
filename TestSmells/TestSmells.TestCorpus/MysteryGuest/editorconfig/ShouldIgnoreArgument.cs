using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace TestProject1
{
    [TestClass]
    public class MysteryGuest_editorconfig_ShouldIgnoreArgument
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var data = File.ReadAllLines(@"C:\Program Files\AMD\atikmdag_dce.log");

            Assert.IsNotNull(data);
        }
    }
}