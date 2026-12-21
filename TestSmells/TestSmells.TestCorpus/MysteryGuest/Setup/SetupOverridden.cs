using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Corpus
{
    // MSTest 3.1.1 runs a setup method through the attribute on the method itself: an override without [TestInitialize] does not run, and neither does
    // the method it overrides (checked with a throwaway class); an override with [TestInitialize] runs in its place. The analyzer follows the same rule.
    public abstract class MysteryGuest_Setup_SetupOverridden_Base
    {
        protected string data;

        [TestInitialize]
        public virtual void Init()
        {
            var path = @"C:\tmp\fake.log";
            data = File.ReadAllText(path);
        }
    }

    [TestClass]
    public class MysteryGuest_Setup_SetupOverridden : MysteryGuest_Setup_SetupOverridden_Base
    {
        public override void Init()
        {
            var path = @"C:\tmp\other.log";
            data = File.ReadAllText(path);
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            Assert.IsNull(data);
        }
    }

    [TestClass]
    public class MysteryGuest_Setup_SetupOverridden_WithAttribute : MysteryGuest_Setup_SetupOverridden_Base
    {
        [TestInitialize]
        public override void Init()
        {
            var path = @"C:\tmp\source.log";
            data = File.ReadAllText(path);
        }

        [TestMethod, Ignore("Smell input, not meant to run: it uses a hard-coded file path")]
        public void TestMethod()
        {
            Assert.IsNull(data);
        }
    }
}