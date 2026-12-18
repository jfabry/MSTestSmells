using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using Alias = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
    public class ObviousFail_ReceiverShapes
    {
        [Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod]
        public void TestMethod1()
        {
            Fail();
            Alias.Fail();
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.Fail();
        }
    }
}