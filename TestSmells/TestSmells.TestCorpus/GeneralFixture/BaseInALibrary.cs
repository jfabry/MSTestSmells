using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Corpus
{
    // A base test class that a test compiles as a project of its own, referenced by the project of ClassWithABaseInALibrary.cs
    public class GeneralFixture_BaseInALibrary
    {
        protected int fromTheBase;

        [TestInitialize]
        public void SetUpTheBase()
        {
            fromTheBase = 1;
        }

        protected void Prepare()
        {
        }
    }
}