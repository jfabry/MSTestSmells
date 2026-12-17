using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    public class GeneralFixture_DependencyOnAnotherField_Mock
    {
    }

    public class GeneralFixture_DependencyOnAnotherField_Sut
    {
        public GeneralFixture_DependencyOnAnotherField_Sut(GeneralFixture_DependencyOnAnotherField_Mock mock)
        {
        }
    }

    [TestClass]
    public class GeneralFixture_DependencyOnAnotherField
    {
        private GeneralFixture_DependencyOnAnotherField_Mock _mock;
        private GeneralFixture_DependencyOnAnotherField_Sut _sut;
        private int field_num1;

        [TestInitialize]
        public void Init()
        {
            _mock = new GeneralFixture_DependencyOnAnotherField_Mock();
            _sut = new GeneralFixture_DependencyOnAnotherField_Sut(_mock);
            field_num1 = 1;
        }

        // Uses _sut, which was built from _mock: _mock is not unused.
        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsNotNull(_sut);
        }

        // Uses _mock, and the dependency does not go the other way: _sut is unused.
        [TestMethod]
        public void TestMethod2()
        {
            Assert.IsNotNull(_mock);
        }
    }
}