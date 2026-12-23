using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    [TestClass]
    public class GeneralFixture_ConstructorAndClassInitialize
    {
        private static string _server;
        private static string _database;
        private readonly string _cart;
        private readonly string _mailer;
        private readonly string _fromAnInitializer = "a field initializer is not setup";
        private readonly string _fromAnUnusedConstructor;

        public GeneralFixture_ConstructorAndClassInitialize()
        {
            _cart = "cart";
            _mailer = "mailer";
        }

        // Nothing calls this constructor, so what it sets is not setup.
        public GeneralFixture_ConstructorAndClassInitialize(string value)
        {
            _fromAnUnusedConstructor = value;
        }

        [ClassInitialize]
        public static void Start(TestContext context)
        {
            _server = "server";
            _database = "database";
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsNotNull(_cart);
            Assert.IsNotNull(_server);
        }
    }

    // MSTest does not run this [ClassInitialize] for a derived class, as it does not say BeforeEachDerivedClass.
    public class GeneralFixture_ConstructorAndClassInitialize_Once
    {
        protected static string _once;

        [ClassInitialize]
        public static void StartOnce(TestContext context)
        {
            _once = "once";
        }
    }

    public class GeneralFixture_ConstructorAndClassInitialize_Base : GeneralFixture_ConstructorAndClassInitialize_Once
    {
        protected static string _each;
        protected string _name;

        protected GeneralFixture_ConstructorAndClassInitialize_Base(string name)
        {
            _name = name;
        }

        [ClassInitialize(InheritanceBehavior.BeforeEachDerivedClass)]
        public static void StartEach(TestContext context)
        {
            _each = "each";
        }
    }

    [TestClass]
    public class GeneralFixture_ConstructorAndClassInitialize_Derived : GeneralFixture_ConstructorAndClassInitialize_Base
    {
        public GeneralFixture_ConstructorAndClassInitialize_Derived() : base("name") { }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.IsTrue(true);
        }
    }
}