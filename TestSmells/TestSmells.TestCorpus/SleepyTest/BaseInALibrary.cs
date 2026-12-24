using System.Threading;

namespace Corpus
{
    // A base test class that a test compiles as a project of its own, referenced by the project of ClassWithABaseInALibrary.cs
    public class SleepyTest_BaseInALibrary
    {
        protected void Pause()
        {
            Thread.Sleep(1);
        }
    }
}