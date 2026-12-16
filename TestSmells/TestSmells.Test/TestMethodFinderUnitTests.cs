using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TestSmells.Test
{
    /// <summary>
    /// Tests of what <see cref="TestMethodFinder"/> lists as test classes and test methods: the command line tool counts them
    /// with it. Whether a method is analyzed as a test is tested through the smells (EmptyTest, IgnoredTest).
    /// </summary>
    [TestClass]
    public class TestMethodFinderUnitTests
    {
        private const string Folder = "TestMethodFinder";

        private static async Task<(TestMethodFinder Finder, Compilation Compilation)> CompileAsync(string source)
        {
            var references = await TestSmellReferenceAssembly.Assemblies().ResolveAsync(LanguageNames.CSharp, CancellationToken.None);
            var compilation = CSharpCompilation.Create("FinderTest", new[] { CSharpSyntaxTree.ParseText(source) }, references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            Assert.IsFalse(compilation.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error), "The source must compile.");

            var finder = new TestMethodFinder(compilation,
                compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute"),
                compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute"));
            return (finder, compilation);
        }

        private static List<string> Sorted(IEnumerable<ISymbol> symbols) => symbols.Select(s => s.Name).OrderBy(n => n).ToList();

        // A [TestClass] nested in another one used to be left out of the counts of the command line tool (which walked the
        // namespaces only), although it is analyzed. A nested class without the attribute is not a test class, and the abstract
        // base counts for its test method but not as a test class.
        [TestMethod]
        public async Task NestedTestClassesAreFound()
        {
            var (finder, compilation) = await CompileAsync(Corpus.Read(Folder, "NestedClasses.cs"));

            CollectionAssert.AreEqual(
                new[] { "TestMethodFinder_NestedClasses", "TestMethodFinder_NestedClasses_Inner" },
                Sorted(finder.GetTestClasses(compilation)));
            CollectionAssert.AreEqual(
                new[] { "InnerTestOne", "InnerTestTwo", "OuterTest", "TestInAbstractBase" },
                Sorted(finder.GetTestMethods(compilation)));
        }
    }
}