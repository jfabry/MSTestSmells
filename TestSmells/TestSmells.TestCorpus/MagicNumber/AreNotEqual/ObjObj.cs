using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{

    public class MagicNumber_AreNotEqual_ObjObj_Car
    {
        string Name;
        public MagicNumber_AreNotEqual_ObjObj_Car(string name)
        {
            Name = name;
        }

    }

    [TestClass]
    public class MagicNumber_AreNotEqual_ObjObj
    {
        [TestMethod]
        public void TestMethod()
        {
            MagicNumber_AreNotEqual_ObjObj_Car a = new MagicNumber_AreNotEqual_ObjObj_Car("a");
            MagicNumber_AreNotEqual_ObjObj_Car b = new MagicNumber_AreNotEqual_ObjObj_Car("b");
            Assert.AreNotEqual(a, b);
        }
    }
}