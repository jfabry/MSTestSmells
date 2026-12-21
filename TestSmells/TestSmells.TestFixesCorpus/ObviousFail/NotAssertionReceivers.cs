using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using Alias = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace Corpus
{
    [Microsoft.VisualStudio.TestTools.UnitTesting.TestClass]
    public class ObviousFail_NotAssertionReceivers
    {
        [Microsoft.VisualStudio.TestTools.UnitTesting.TestMethod]
        public void TestMethod1()
        {
            var o = new object();
            AreNotEqual(o, o);
            Alias.AreNotSame(o, o, "alias");
            AreNotEqual<object>(o, o);
        }
    }
}