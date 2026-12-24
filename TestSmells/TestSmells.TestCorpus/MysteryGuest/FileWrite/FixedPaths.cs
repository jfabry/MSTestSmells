using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    [TestClass]
    public class MysteryGuest_FileWrite_FixedPaths
    {
        private const string Folder = @"C:\tmp";
        private readonly string field = @"C:\tmp\field.log";

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void OtherFileThanTheOneWritten()
        {
            var data = File.ReadAllText(@"C:\tmp\data.log");
            File.WriteAllText(@"C:\tmp\out.log", data);
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void PathsPutTogether()
        {
            var folder = Folder;
            File.WriteAllText(Path.Combine(folder, "made.log"), "text");
            Assert.IsNotNull(File.ReadAllText(folder + @"\made.log"));
            Assert.IsNotNull(File.ReadAllText($"{Folder}/MADE.log"));
            Assert.IsNotNull(File.ReadAllText(Path.Combine(folder, "data.log")));
            Assert.IsNotNull(File.ReadAllText(folder + @"\other.log"));
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void ComputedPaths()
        {
            var temp = Path.GetTempFileName();
            File.WriteAllText(temp, "text");
            var appended = @"C:\tmp\";
            appended += temp;
            Assert.IsNotNull(File.ReadAllText(temp));
            Assert.IsNotNull(File.ReadAllText(Path.Combine(Folder, temp)));
            Assert.IsNotNull(File.ReadAllText(appended));
            Assert.IsNotNull(File.ReadAllText(field));
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void CopiesAndMoves()
        {
            var temp = Path.GetTempFileName();
            File.Copy(@"C:\tmp\data.log", temp);
            new FileInfo(@"C:\tmp\info.log").CopyTo(temp);
            Directory.Move(@"C:\tmp\folder", temp);
            File.Copy(temp, temp + ".bak");
            File.WriteAllText(@"C:\tmp\made.log", "text");
            File.Move(@"C:\tmp\made.log", @"C:\tmp\moved.log");
            Assert.IsNotNull(File.ReadAllText(@"C:\tmp\moved.log"));
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void InfosAndStreams()
        {
            var info = new FileInfo(@"C:\tmp\info.log");
            using (info.CreateText()) { }
            using (info.OpenText()) { }
            using (var stream = new FileStream(@"C:\tmp\stream.log", FileMode.Open))
            {
                stream.WriteByte(1);
            }
            Assert.IsNotNull(File.ReadAllText(@"C:\tmp\stream.log"));
            Directory.CreateDirectory(@"C:\tmp\made");
            Assert.IsNotNull(Directory.GetFiles(@"C:\tmp\made"));
            using (new FileStream(@"C:\tmp\read.log", FileMode.Open)) { }
        }
    }
}