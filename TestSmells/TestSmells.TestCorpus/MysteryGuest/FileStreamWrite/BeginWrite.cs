using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileStreamWrite_BeginWrite
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            var file = new FileStream(path, FileMode.Open);
            var arr = new byte[file.Length];
            var callback = new AsyncCallback(Call);
            var data = file.BeginWrite(arr, 2, 1, callback, arr);

            Assert.IsNotNull(data);
        }

        public void Call(IAsyncResult ar)
        {
            throw new NotImplementedException();
        }
    }
}