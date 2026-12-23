using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TestSmells
{
    /// <summary>
    /// Decides which methods of a compilation are the test methods the smells look at: a method with the [TestMethod] attribute
    /// (applied to the method itself, subclasses such as [DataTestMethod] count) that is declared in a test class. An override
    /// does not inherit the attribute from the method it overrides, because MSTest does not run it either.
    /// A test class is
    /// <list type="bullet">
    /// <item>a class with the [TestClass] attribute;</item>
    /// <item>a class that a [TestClass] of the same compilation derives from, directly or indirectly: MSTest runs the test methods
    /// of such a base class in each derived [TestClass], whether or not the base class has the attribute itself;</item>
    /// <item>an abstract class, which can only be used through a subclass. This covers a base class that lives in another project
    /// than the [TestClass]es that derive from it.</item>
    /// </list>
    /// A concrete class with [TestMethod]s that no [TestClass] derives from is not a test class: MSTest never runs it.
    /// The setup methods of a test class, the ones with [TestInitialize] or [ClassInitialize], are found too (<see cref="IsSetupMethod"/>).
    /// One instance is made per compilation and is safe to use from concurrent analysis actions.
    /// </summary>
    public sealed class TestMethodFinder
    {
        private readonly INamedTypeSymbol testClassAttr;
        private readonly INamedTypeSymbol testMethodAttr;
        // [TestInitialize] and [ClassInitialize], the ones that exist in the compilation
        private readonly INamedTypeSymbol[] setupAttrs;
        // Original definitions of all base types of the [TestClass]es in the compilation; only built when a [TestMethod], a
        // [TestInitialize] or a [ClassInitialize] turns up in a class that is neither a [TestClass] nor abstract, so most projects
        // never pay for the walk over their types.
        private readonly Lazy<HashSet<INamedTypeSymbol>> baseTypesOfTestClasses;

        public TestMethodFinder(Compilation compilation, INamedTypeSymbol testClassAttr, INamedTypeSymbol testMethodAttr)
        {
            this.testClassAttr = testClassAttr;
            this.testMethodAttr = testMethodAttr;
            setupAttrs = new[] { "TestInitializeAttribute", "ClassInitializeAttribute" }
                .Select(name => compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting." + name))
                .Where(attr => attr != null)
                .ToArray();
            baseTypesOfTestClasses = new Lazy<HashSet<INamedTypeSymbol>>(() =>
            {
                var baseTypes = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
                foreach (var type in GetTestClasses(compilation))
                {
                    for (var baseType = type.BaseType; baseType != null; baseType = baseType.BaseType)
                    {
                        baseTypes.Add(baseType.OriginalDefinition);
                    }
                }
                return baseTypes;
            });
        }

        /// <summary>
        /// True if the method has the [TestMethod] attribute (or a subclass of it) and is declared in a test class, see the
        /// description of the class.
        /// </summary>
        public bool IsTestMethod(IMethodSymbol method)
        {
            if (!TestUtils.AttributeIsInSymbol(testMethodAttr, method)) { return false; }

            return IsTestClass(method.ContainingType);
        }

        /// <summary>
        /// True if the method has the [TestInitialize] or [ClassInitialize] attribute (applied to the method itself) and is declared
        /// in a test class: the setup that runs for the tests of the class. A setup method of a class that is not run as a test class
        /// never runs.
        /// </summary>
        public bool IsSetupMethod(IMethodSymbol method)
        {
            return setupAttrs.Any(attr => TestUtils.AttributeIsInSymbol(attr, method)) && IsTestClass(method.ContainingType);
        }

        // A [TestClass], a class that a [TestClass] of the compilation derives from, or an abstract class, see the description of the type
        private bool IsTestClass(INamedTypeSymbol type)
        {
            if (type is null) { return false; }

            return TestUtils.AttributeIsInSymbol(testClassAttr, type)
                || (type.TypeKind == TypeKind.Class && type.IsAbstract && !type.IsStatic)
                || baseTypesOfTestClasses.Value.Contains(type.OriginalDefinition);
        }

        /// <summary>
        /// The classes of the compilation's own source that have the [TestClass] attribute (or a subclass of it), nested classes
        /// included. The command line tool uses it for its count of test classes. A class in generated code is counted too, although
        /// the analyzers skip generated code.
        /// </summary>
        public IEnumerable<INamedTypeSymbol> GetTestClasses(Compilation compilation)
        {
            return GetSourceTypes(compilation.Assembly.GlobalNamespace).Where(type => TestUtils.AttributeIsInSymbol(testClassAttr, type));
        }

        /// <summary>
        /// The test methods (see <see cref="IsTestMethod"/>) declared in the compilation's own source, nested classes included:
        /// the ones the analyzers look at, except that a method in generated code is listed too: the analyzers skip generated code
        /// (<c>GeneratedCodeAnalysisFlags.None</c>) and this does not tell it apart. The command line tool uses it for its count and
        /// its list of test methods, so these can be higher than the number of methods that are analyzed.
        /// </summary>
        public IEnumerable<IMethodSymbol> GetTestMethods(Compilation compilation)
        {
            return GetSourceTypes(compilation.Assembly.GlobalNamespace)
                .SelectMany(type => type.GetMembers().OfType<IMethodSymbol>())
                .Where(IsTestMethod);
        }

        // Every type declared below the namespace or type, nested types included
        private static IEnumerable<INamedTypeSymbol> GetSourceTypes(INamespaceOrTypeSymbol container)
        {
            foreach (var type in container.GetTypeMembers())
            {
                yield return type;
                foreach (var nested in GetSourceTypes(type))
                {
                    yield return nested;
                }
            }

            if (container is INamespaceSymbol ns)
            {
                foreach (var child in ns.GetNamespaceMembers())
                {
                    foreach (var type in GetSourceTypes(child))
                    {
                        yield return type;
                    }
                }
            }
        }
    }
}