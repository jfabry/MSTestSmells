using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class EmptyTest_CombinedBody
    {
        [TestMethod]
        public void TestMethod1()
        {
            throw new NotImplementedException();
            ;
            {
            }
            int x = 0;
            {
                return;
            }
        }
    }
}