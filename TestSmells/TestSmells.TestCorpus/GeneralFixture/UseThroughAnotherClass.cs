using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public class GeneralFixture_UseThroughAnotherClass_Reader
    {
        public static int Read(GeneralFixture_UseThroughAnotherClass fixture)
        {
            return fixture.Value;
        }
    }

    [TestClass]
    public class GeneralFixture_UseThroughAnotherClass
    {
        internal int Value;

        [TestInitialize]
        public void Init()
        {
            Value = 1;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(1, GeneralFixture_UseThroughAnotherClass_Reader.Read(this));
        }
    }
}