using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    // Classes and test methods the command line tool counts (through TestMethodFinder): Outer and Inner are test classes, so are
    // their test methods (four in all with the one in the abstract base). The nested class without [TestClass] is not run by
    // MSTest, so it is not a test class and its method is not a test; the abstract class is not a test class either, but its
    // test method is run through a subclass, so it counts.
    [TestClass]
    public class TestMethodFinder_NestedClasses
    {
        [TestMethod]
        public void OuterTest()
        {
        }

        [TestClass]
        public class TestMethodFinder_NestedClasses_Inner
        {
            [TestMethod]
            public void InnerTestOne()
            {
            }

            [TestMethod]
            public void InnerTestTwo()
            {
            }
        }

        public class TestMethodFinder_NestedClasses_NotATestClass
        {
            [TestMethod]
            public void NeverRuns()
            {
            }
        }
    }

    public abstract class TestMethodFinder_NestedClasses_Base
    {
        [TestMethod]
        public void TestInAbstractBase()
        {
        }
    }
}