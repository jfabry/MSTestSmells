using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection.Metadata;

namespace TestSmells.Compendium.IgnoredTest
{
    public class IgnoredTestAnalyzer
    {
        public const string DiagnosticId = "IgnoredTest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);



        // A test is ignored by an [Ignore] on its method, or on its class or on any base class of its class: MSTest skips the tests
        // of a [TestClass] whose base class is [Ignore]d too (checked by running them with MSTest 3.1.1: those of the base class
        // and those declared in the derived class). Every (test, attribute) pair is reported once, at the attribute, from
        // one of two actions: the one for the method takes its own attribute and those of its base classes, the one for the class
        // takes the tests declared in the class and in its base classes (the ones that a derived class ignores).

        /// <summary>
        /// Reports, for each test method (see <see cref="TestMethodFinder"/>), the [Ignore] attribute on the method and the ones on
        /// the base classes of its class, at the location of the attribute. The attribute on the class itself, and on the classes
        /// derived from the method's class, is reported by <see cref="CheckTypeSymbol"/>.
        /// </summary>
        internal static Action<SymbolAnalysisContext> CheckMethodSymbol(INamedTypeSymbol ignoreAttr, TestMethodFinder testMethods)
        {
            return (context) =>
            {
                var method = (IMethodSymbol)context.Symbol;
                if (!testMethods.IsTestMethod(method)) { return; }

                ReportAttributes(context, method, IgnoreAttributes(ignoreAttr, method, context.Compilation));
                for (var baseType = method.ContainingType.BaseType; baseType != null; baseType = baseType.BaseType)
                {
                    ReportAttributes(context, method, IgnoreAttributes(ignoreAttr, baseType, context.Compilation));
                }
            };
        }

        /// <summary>
        /// Reports the [Ignore] attribute on a class, at its location, for each test method declared in the class or in one of its
        /// base classes (which a test class derived from this one runs, and ignores).
        /// </summary>
        internal static Action<SymbolAnalysisContext> CheckTypeSymbol(INamedTypeSymbol ignoreAttr, TestMethodFinder testMethods)
        {
            return (context) =>
            {
                var type = (INamedTypeSymbol)context.Symbol;
                var attributes = IgnoreAttributes(ignoreAttr, type, context.Compilation).ToList();
                if (attributes.Count == 0) { return; }

                for (var declaring = type; declaring != null; declaring = declaring.BaseType)
                {
                    // The original definition, which is what the action for the method sees, for a generic base class
                    foreach (var method in declaring.OriginalDefinition.GetMembers().OfType<IMethodSymbol>().Where(testMethods.IsTestMethod))
                    {
                        ReportAttributes(context, method, attributes);
                    }
                }
            };
        }

        /// <summary>
        /// The [Ignore] attributes on the symbol that can be reported: the ones written in this compilation. The one of a class from a
        /// DLL has no location, and Roslyn does not allow a diagnostic in a file of another project of the solution.
        /// </summary>
        private static IEnumerable<AttributeData> IgnoreAttributes(INamedTypeSymbol ignoreAttr, ISymbol symbol, Compilation compilation)
        {
            return symbol.GetAttributes().Where(attr => TestUtils.SymbolEquals(attr.AttributeClass, ignoreAttr)
                && attr.ApplicationSyntaxReference != null && compilation.ContainsSyntaxTree(attr.ApplicationSyntaxReference.SyntaxTree));
        }

        private static void ReportAttributes(SymbolAnalysisContext context, IMethodSymbol method, IEnumerable<AttributeData> attributes)
        {
            //Done manually to get location of ignore attribute
            foreach (var attr in attributes)
            {
                var diagnostic = Diagnostic.Create(Rule, attr.ApplicationSyntaxReference.GetSyntax().GetLocation(), properties: TestUtils.ImmProperty("MethodName", method.ToString()), method.Name);
                context.ReportDiagnostic(diagnostic);
            }
        }


    }
}
