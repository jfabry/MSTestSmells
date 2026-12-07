using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileStreamRead_Read
    {
        [TestMethod]
        public void TestMethod()
        {
            var path = @"C:\Program Files\AMD\atikmdag_dce.log";
            var file = new FileStream(path, FileMode.Open);
            var arr = new byte[file.Length];
            var data = file.Read(arr, 1, 2);

            Assert.IsNotNull(data);
        }

    }
}