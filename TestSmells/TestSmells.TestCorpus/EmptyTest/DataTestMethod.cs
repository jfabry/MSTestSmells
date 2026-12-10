using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EmptyTest_DataTestMethod
    {
        [DataTestMethod]
        [DataRow(1)]
        public void TestMethod1(int value)
        {

        }
    }
}
