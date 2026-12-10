using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Concurrent;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace TestSmells
{
    public class TestUtils
    {
        public static readonly string[] AssertionMethodNames = {
            //Assert
            "AreEqual",//expected, actual
            "AreNotEqual",//notExpected, actual
            "AreNotSame",//notExpected, actual
            "AreSame",//expected, actual
            "Fail",
            "Inconclusive",
            "IsFalse",//condition
            "IsInstanceOfType",//value, expectedType
            "IsNotInstanceOfType",//value, wrongType
            "IsNotNull",//value
            "IsNull",//value
            "IsTrue",//condition
            "ThrowsException",//action
            "ThrowsExceptionAsync",//action
            //CollectionAssert
            "AllItemsAreInstancesOfType",//collection, expectedType
            "AllItemsAreNotNull",//collection
            "AllItemsAreUnique",//collection
            "AreEqual",//expected, actual
            "AreEquivalent",//expected, actual
            "AreNotEqual",//notExpected, actual
            "AreNotEquivalent",//expected, actual
            "Contains",//collection, element
            "DoesNotContain",//collection, element
            "IsNotSubsetOf",//subset, superset
            "IsSubsetOf",//subset, superset
            //StringAssert
            "Contains",//value, substring
            "DoesNotMatch",//value, pattern
            "EndsWith",//value, substring
            "Matches",//value, pattern
            "StartsWith",//value, substring
        };
        /// <summary>
        /// The block operation (the body) of the method, or null if there is none.
        /// </summary>
        public static IBlockOperation GetBlockOperation(OperationBlockAnalysisContext context)
        {
            return (IBlockOperation)context.OperationBlocks.Where(op => op.Kind == OperationKind.Block).FirstOrDefault();
        }

        /// <summary>
        /// True if the symbol has an attribute applied directly to it whose class is the given one or derives from it, so that
        /// <c>[DataTestMethod]</c> counts as a <c>[TestMethod]</c>. Attributes inherited from a base class or overridden member are
        /// not considered.
        /// </summary>
        public static bool AttributeIsInSymbol(INamedTypeSymbol attribute, ISymbol symbol)
        {
            return symbol.GetAttributes().Any(attr => DerivesFromOrIs(attr.AttributeClass, attribute));
        }

        private static bool DerivesFromOrIs(INamedTypeSymbol type, INamedTypeSymbol baseType)
        {
            for (; type != null; type = type.BaseType)
            {
                if (TestUtils.SymbolEquals(type, baseType)) { return true; }
            }
            return false;
        }

        /// <summary>
        /// True if the method being analyzed has the [TestMethod] attribute and is declared in a class with the [TestClass]
        /// attribute (symbol action version). Subclasses of those attributes, such as [DataTestMethod], count.
        /// </summary>
        public static bool TestMethodInTestClass(SymbolAnalysisContext context, INamedTypeSymbol testClassAttr, INamedTypeSymbol testMethodAttr)
        {
            var methodSymbol = (IMethodSymbol)context.Symbol;
            var containerClass = methodSymbol.ContainingSymbol;
            if (containerClass is null) { return false; }

            return AttributeIsInSymbol(testClassAttr, containerClass) && AttributeIsInSymbol(testMethodAttr, methodSymbol);

        }
        /// <summary>
        /// Same check as the symbol action version ([TestMethod] and [TestClass] attributes or subclasses of them), for the
        /// symbol-start context.
        /// </summary>
        public static bool TestMethodInTestClass(SymbolStartAnalysisContext context, INamedTypeSymbol testClassAttr, INamedTypeSymbol testMethodAttr)
        {
            var methodSymbol = (IMethodSymbol)context.Symbol;
            var containerClass = methodSymbol.ContainingSymbol;
            if (containerClass is null) { return false; }

            return AttributeIsInSymbol(testClassAttr, containerClass) && AttributeIsInSymbol(testMethodAttr, methodSymbol);

        }

        /// <summary>
        /// All overloads of the methods in nameList (default: AssertionMethodNames) on Assert, StringAssert and CollectionAssert;
        /// a type that is missing from the compilation is skipped.
        /// </summary>
        public static IMethodSymbol[] GetAssertionMethodSymbols(Compilation compilation, string[] nameList = null)
        {
            INamedTypeSymbol[] assertTypes = {
                compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.Assert"),
                compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.StringAssert"),
                compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.CollectionAssert"),
            };

            if (nameList == null)
            {
                nameList = AssertionMethodNames;
            }

            var assertionSymbols = new List<IMethodSymbol>();
            foreach (var assertType in assertTypes.Where(a => a != null))
            {
                foreach (var function in nameList)
                {
                    assertionSymbols.AddRange(from m in assertType.GetMembers(function) select (IMethodSymbol)m);
                }
            }

            return assertionSymbols
                    .Distinct<IMethodSymbol>(SymbolEqualityComparer.Default)
                    .ToArray();
        }

        /// <summary>
        /// True if the method, taken by its original definition so that a generic instance such as <c>AreEqual&lt;int&gt;</c>
        /// matches <c>AreEqual&lt;T&gt;</c>, equals a symbol in the list. The list entries are compared as given, so they must
        /// themselves be original definitions.
        /// </summary>
        public static bool MethodIsInList(IMethodSymbol symbol, IEnumerable<ISymbol> methodList)
        {
            if (symbol == null) return false;

            return methodList.Any(function => SymbolEquals(symbol.OriginalDefinition, function));

        }

        public static bool SymbolEquals(ISymbol s1, ISymbol s2)
        {
            return SymbolEqualityComparer.Default.Equals(s1, s2);
        }

        /// <summary>
        /// The "MethodName" diagnostic property: the display string of the test method (parameter list included), which the CLI
        /// per-method summary reads. GeneralFixture builds its own property instead, holding the [TestInitialize] method.
        /// This overload takes the method from a symbol analysis context.
        /// </summary>
        public static ImmutableDictionary<string, string> MethodNameProperty(SymbolAnalysisContext context)
        {
            return new Dictionary<string, string> { { "MethodName", context.Symbol.ToString() } }.ToImmutableDictionary();
        }

        /// <summary>
        /// The "MethodName" diagnostic property: the display string of the test method (parameter list included), which the CLI
        /// per-method summary reads. GeneralFixture builds its own property instead, holding the [TestInitialize] method.
        /// This overload takes the method from an operation block analysis context.
        /// </summary>
        public static ImmutableDictionary<string, string> MethodNameProperty(OperationBlockAnalysisContext context)
        {
            return new Dictionary<string, string> { { "MethodName", context.OwningSymbol.ToString() } }.ToImmutableDictionary();
        }

        /// <summary>
        /// The "MethodName" diagnostic property: the display string of the test method (parameter list included), which the CLI
        /// per-method summary reads. GeneralFixture builds its own property instead, holding the [TestInitialize] method.
        /// This overload takes the method from an operation analysis context.
        /// </summary>
        public static ImmutableDictionary<string, string> MethodNameProperty(OperationAnalysisContext context)
        {
            return new Dictionary<string, string> { { "MethodName", context.ContainingSymbol.ToString() } }.ToImmutableDictionary();
        }

        public static ImmutableDictionary<string, string> ImmProperty(string key, string value)
        {
            return new Dictionary<string, string> { { key, value } }.ToImmutableDictionary();
        }

        /// <summary>
        /// Returns an operation action that adds every invocation of one of the assertion methods to the bag, for a
        /// symbol-end action to analyze.
        /// </summary>
        public static Action<OperationAnalysisContext> CollectAssertions(IEnumerable<IMethodSymbol> assertionSymbols, ConcurrentBag<IInvocationOperation> assertionBag)
        {
            return (OperationAnalysisContext context) =>
            {
                var invocation = (IInvocationOperation)context.Operation;
                if (MethodIsInList(invocation.TargetMethod, assertionSymbols))
                {
                    assertionBag.Add(invocation);
                }
            };
        }


    }
}
