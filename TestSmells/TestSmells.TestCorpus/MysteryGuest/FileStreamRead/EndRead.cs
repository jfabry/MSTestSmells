using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileStreamRead_EndRead
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            var file = new FileStream(path, FileMode.Open);

            var data = file.EndRead(CallEnd());

            Assert.IsNotNull(data);
        }

        public IAsyncResult CallEnd()
        {
            throw new NotImplementedException();
        }
    }
}