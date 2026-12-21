using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    // The attribute is on one part of the class, the test methods are in both
    [TestClass]
    public partial class TestMethodFinder_PartialClass
    {
        [TestMethod]
        public void InTheFirstPart()
        {
        }
    }

    public partial class TestMethodFinder_PartialClass
    {
        [TestMethod]
        public void InTheSecondPart()
        {
        }
    }
}