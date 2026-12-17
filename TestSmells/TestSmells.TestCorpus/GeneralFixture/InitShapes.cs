using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public struct GeneralFixture_InitShapes_Point
    {
        public int X;
    }

    [TestClass]
    public class GeneralFixture_InitShapes
    {
        public int Prop { get; set; }
        private int _a;
        private int _b;
        private string _c;
        private int _d;
        private int _e;
        private int _f;
        private GeneralFixture_InitShapes_Point _s;

        [TestInitialize]
        public void Init()
        {
            Prop = 1;
            (_a, _b) = (1, 2);
            _c ??= "x";
            int.TryParse("1", out _d);
            _e += 1;
            _f++;
            _s.X = 1;
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(true);
        }
    }
}