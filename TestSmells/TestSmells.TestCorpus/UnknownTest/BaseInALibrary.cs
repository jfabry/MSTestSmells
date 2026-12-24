using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    // A base test class that a test compiles as a project of its own, referenced by the project of ClassWithABaseInALibrary.cs
    public class UnknownTest_BaseInALibrary
    {
        protected void Check()
        {
            Assert.IsTrue(true);
        }
    }
}