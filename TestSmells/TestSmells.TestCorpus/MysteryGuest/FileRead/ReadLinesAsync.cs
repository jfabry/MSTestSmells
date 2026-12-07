using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Collections.Generic;
namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileRead_ReadLinesAsync
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public async System.Threading.Tasks.Task TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            await foreach (var data in  File.ReadLinesAsync(path))
                {Assert.IsNotNull(data);}

            
        }
    }
}