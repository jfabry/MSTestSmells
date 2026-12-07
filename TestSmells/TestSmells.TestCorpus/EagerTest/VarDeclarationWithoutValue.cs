using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Corpus
{
    [TestClass]
    public class EagerTest_VarDeclarationWithoutValue
    {
        [TestMethod]
        public void TestMethod1()
        {

            bool ex1;
            var a = new EagerTest_VarDeclarationWithoutValue_Car();
            var b = new EagerTest_VarDeclarationWithoutValue_Car();

            ex1 = a.Contains(1);
            var ex2 = a.Equals(b);

            Assert.IsTrue(ex1);
            Assert.IsTrue(ex2);
        }
    }
    public class EagerTest_VarDeclarationWithoutValue_Car
    {
        public EagerTest_VarDeclarationWithoutValue_Car() { }
        public bool Contains(int a)
        {
            return a == 1;
        }
        public bool Equals(EagerTest_VarDeclarationWithoutValue_Car other)
        {
            return other == this;
        }
    }
}