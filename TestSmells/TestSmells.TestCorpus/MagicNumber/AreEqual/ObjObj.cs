using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{

    public class MagicNumber_AreEqual_ObjObj_Car
    {
        string Name;
        public MagicNumber_AreEqual_ObjObj_Car(string name)
        {
            Name = name;
        }

    }

    [TestClass]
    public class MagicNumber_AreEqual_ObjObj
    {
        [TestMethod]
        public void TestMethod()
        {
            MagicNumber_AreEqual_ObjObj_Car a = new MagicNumber_AreEqual_ObjObj_Car("a");
            MagicNumber_AreEqual_ObjObj_Car b = new MagicNumber_AreEqual_ObjObj_Car("b");
            Assert.AreEqual(a, b);
        }
    }
}