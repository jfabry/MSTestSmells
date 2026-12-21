using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using static System.IO.File;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_Shapes_LambdasLocalFunctionsUsingStatic
    {
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void InALambda()
        {
            Func<string> read = () => System.IO.File.ReadAllText(@"C:\tmp\fake.log");
            Assert.IsNotNull(read());
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void InALocalFunction()
        {
            string Read() { return System.IO.File.ReadAllText(@"C:\tmp\fake.log"); }
            Assert.IsNotNull(Read());
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void UsingStatic()
        {
            Assert.IsNotNull(ReadAllText(@"C:\tmp\fake.log"));
        }

        // A write in a lambda is a write of the method: it exempts the read
        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void AWriteInALambdaExemptsTheRead()
        {
            Action write = () => System.IO.File.WriteAllText(@"C:\tmp\fake.log", "text");
            write();
            Assert.IsNotNull(System.IO.File.ReadAllText(@"C:\tmp\fake.log"));
        }
    }
}