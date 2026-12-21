using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Concurrent;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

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
        /// All overloads of the methods in nameList (default: AssertionMethodNames) on Assert, StringAssert and CollectionAssert;
        /// a type that is missing from the compilation is skipped. It is a set (compared by symbol equality) because every
        /// invocation of a test is looked up in it, see <see cref="MethodIsInList(IMethodSymbol, HashSet{IMethodSymbol})"/>.
        /// </summary>
        public static HashSet<IMethodSymbol> GetAssertionMethodSymbols(Compilation compilation, string[] nameList = null)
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

            return new HashSet<IMethodSymbol>(assertionSymbols, SymbolEqualityComparer.Default);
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

        /// <summary>
        /// Same check as <see cref="MethodIsInList(IMethodSymbol, IEnumerable{ISymbol})"/> for a set of method symbols compared by
        /// symbol equality (as <see cref="GetAssertionMethodSymbols"/> returns), with a hash lookup instead of a scan of the list.
        /// The assertion lists have more than 150 entries and every invocation of a test is checked against several of them, so
        /// the scan was measurable: about 6 microseconds per call against 0.05 for the lookup.
        /// </summary>
        public static bool MethodIsInList(IMethodSymbol symbol, HashSet<IMethodSymbol> methodSet)
        {
            if (symbol == null) return false;

            return methodSet.Contains(symbol.OriginalDefinition);
        }

        /// <summary>
        /// The value that <paramref name="read"/> makes from the analyzer config options of the file the operation is in, kept in
        /// <paramref name="cache"/> per syntax tree. Reading and splitting a setting for every invocation or literal of a test
        /// method is wasteful, so an analysis makes one cache per test method (its operations are normally all in one file) and the
        /// setting is read once per method, and only when it is needed.
        /// </summary>
        public static T GetOptionsOfFile<T>(OperationAnalysisContext context, ConcurrentDictionary<SyntaxTree, T> cache, Func<AnalyzerConfigOptions, T> read)
        {
            return GetOptionsOfFile(context.Options, context.FilterTree, cache, read);
        }

        /// <summary>
        /// Same as the overload for an operation analysis context, for an analysis that has no such context (an operation block
        /// action): the options and the syntax tree of the operation are given.
        /// </summary>
        public static T GetOptionsOfFile<T>(AnalyzerOptions options, SyntaxTree tree, ConcurrentDictionary<SyntaxTree, T> cache, Func<AnalyzerConfigOptions, T> read)
        {
            return cache.GetOrAdd(tree, t => read(options.AnalyzerConfigOptionsProvider.GetOptions(t)));
        }

        /// <summary>
        /// The calls, from the innermost out, whose method is in the set and that have the operation inside a lambda that is one of
        /// their arguments, however deeply nested in that lambda: for the <c>ThrowsException</c> assertions, the ones whose action
        /// contains the operation.
        /// </summary>
        public static IEnumerable<IInvocationOperation> EnclosingActionInvocations(IOperation operation, HashSet<IMethodSymbol> methods)
        {
            for (var current = operation.Parent; current != null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation
                    && current.Parent is IDelegateCreationOperation { Parent: IArgumentOperation { Parent: IInvocationOperation invocation } }
                    && MethodIsInList(invocation.TargetMethod, methods))
                {
                    yield return invocation;
                }
            }
        }

        /// <summary>
        /// True if the method (or the type, for a call that is bound at run time) is declared in the System namespace or one below it
        /// (System.IO, System.Linq, ...), whichever assembly defines it: the namespace is identified by name, because System is spread
        /// over many assemblies. EagerTest does not count such methods as methods under test and UnknownTest does not count them as
        /// assertions by name. False for null.
        /// </summary>
        public static bool IsSystemMethod(ISymbol method)
        {
            var ns = method?.ContainingNamespace;
            while (ns != null && !ns.IsGlobalNamespace)
            {
                if (ns.ContainingNamespace != null && ns.ContainingNamespace.IsGlobalNamespace) { return ns.Name == "System"; }
                ns = ns.ContainingNamespace;
            }
            return false;
        }

        public static bool SymbolEquals(ISymbol s1, ISymbol s2)
        {
            return SymbolEqualityComparer.Default.Equals(s1, s2);
        }

        /// <summary>
        /// The constant value of <paramref name="operation"/>, looking through the conversions that do not call a user-defined operator:
        /// the compiler makes no constant of <c>(bool?)false</c>, but the constant under the conversion is what the value is. No value
        /// (<c>HasValue</c> false) when there is no such constant; a null value is the constant <c>null</c>.
        /// </summary>
        public static Optional<object> ConstantValueThroughConversions(IOperation operation)
        {
            var constant = operation.ConstantValue;
            while (!constant.HasValue && operation is IConversionOperation conversion && conversion.OperatorMethod == null)
            {
                operation = conversion.Operand;
                constant = operation.ConstantValue;
            }
            return constant;
        }

        /// <summary>
        /// The source text of <paramref name="node"/> on one line, to put in a diagnostic message: the CLI writes the message into a
        /// tab-separated row, where a line break (or a tab) would split it, and an editor shows a message on one line anyway. The tokens
        /// are kept as written; the trivia between two tokens (white space, line breaks, comments) is left out and gives a single space
        /// where there was any. A line break or a tab inside a token (a verbatim string) is a space too.
        /// </summary>
        public static string OneLine(SyntaxNode node)
        {
            var text = new StringBuilder();
            var previousHasTrailingTrivia = false;
            foreach (var token in node.DescendantTokens())
            {
                if (text.Length > 0 && (previousHasTrailingTrivia || token.HasLeadingTrivia)) { text.Append(' '); }
                text.Append(token.Text);
                previousHasTrailingTrivia = token.HasTrailingTrivia;
            }
            return Regex.Replace(text.ToString().Replace("\t", " "), @"\s*[\r\n]+\s*", " ");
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
        /// symbol-end action to analyze. It has to be registered for <c>OperationKind.Invocation</c> and
        /// <c>OperationKind.DynamicInvocation</c>: a call with a dynamic argument ends up in the bag as an
        /// <see cref="IDynamicInvocationOperation"/> when <see cref="IsDynamicAssertionCall"/> says it is an assertion, so a
        /// consumer that needs the target method has to filter the bag for <see cref="IInvocationOperation"/>.
        /// </summary>
        public static Action<OperationAnalysisContext> CollectAssertions(HashSet<IMethodSymbol> assertionSymbols, ConcurrentBag<IOperation> assertionBag)
        {
            return (OperationAnalysisContext context) =>
            {
                if (context.Operation is IInvocationOperation invocation)
                {
                    if (MethodIsInList(invocation.TargetMethod, assertionSymbols))
                    {
                        assertionBag.Add(invocation);
                    }
                }
                else if (context.Operation is IDynamicInvocationOperation dynamicInvocation)
                {
                    if (IsDynamicAssertionCall(dynamicInvocation, assertionSymbols))
                    {
                        assertionBag.Add(dynamicInvocation);
                    }
                }
            };
        }

        /// <summary>
        /// The name of the member a dynamic invocation calls (<c>"AreEqual"</c> for <c>Assert.AreEqual(1, d)</c>), or null if it
        /// does not call a named member (<c>d(1)</c>).
        /// </summary>
        public static string DynamicInvocationName(IDynamicInvocationOperation invocation)
        {
            return (invocation.Operation as IDynamicMemberReferenceOperation)?.MemberName;
        }

        /// <summary>
        /// True if the call is one of the assertion methods. When an argument is <c>dynamic</c> the overload is chosen at run time,
        /// so the call has no target method and cannot be looked up in the list; it is recognized by the type it is called on and
        /// the name instead (<c>Assert.AreEqual(1, d)</c>), whichever overload that would be.
        /// </summary>
        public static bool IsDynamicAssertionCall(IDynamicInvocationOperation invocation, IEnumerable<IMethodSymbol> assertionSymbols)
        {
            var member = invocation.Operation as IDynamicMemberReferenceOperation;
            if (member?.ContainingType == null) { return false; }

            return assertionSymbols.Any(symbol => symbol.Name == member.MemberName && SymbolEquals(symbol.ContainingType, member.ContainingType));
        }


    }
}
