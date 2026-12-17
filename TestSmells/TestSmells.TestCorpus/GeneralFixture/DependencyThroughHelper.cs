using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public class GeneralFixture_DependencyThroughHelper_Mock
    {
    }

    public class GeneralFixture_DependencyThroughHelper_Sut
    {
        public GeneralFixture_DependencyThroughHelper_Sut(GeneralFixture_DependencyThroughHelper_Mock mock)
        {
        }
    }

    [TestClass]
    public class GeneralFixture_DependencyThroughHelper
    {
        private GeneralFixture_DependencyThroughHelper_Mock _mock;
        private GeneralFixture_DependencyThroughHelper_Sut _sut;

        [TestInitialize]
        public void Init()
        {
            _mock = new GeneralFixture_DependencyThroughHelper_Mock();
            _sut = Create();
        }

        private GeneralFixture_DependencyThroughHelper_Sut Create() => new GeneralFixture_DependencyThroughHelper_Sut(_mock);

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsNotNull(_sut);
        }
    }
}