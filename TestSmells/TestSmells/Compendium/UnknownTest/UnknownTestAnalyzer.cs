using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;


namespace TestSmells.Compendium.UnknownTest
{
    public class UnknownTestAnalyzer
    {
        public const string DiagnosticId = "UnknownTest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        /// <summary>
        /// During the analysis of a test method, collects the calls that make it a test with an assertion: the ones that count as
        /// assertions (see CountsAsAssertion), including calls with a dynamic argument and calls that do not bind (the code is being
        /// typed), and the uses of helpers that make one (see <see cref="HelperMethods"/>); the verdict is given when the method
        /// ends. A method without a body (abstract) has nothing to look at, and one with an attribute that derives from
        /// <paramref name="expectedExceptionBase"/> (<c>[ExpectedException]</c>; null if the compilation has none) has its assertion
        /// in the attribute: neither is reported.
        /// </summary>
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, HashSet<IMethodSymbol> assertionSymbols, INamedTypeSymbol expectedExceptionBase,
            HelperMethods helpers)
        {
            if (context.Symbol is IMethodSymbol method && (method.IsAbstract || method.IsExtern || ExpectsAnException(method, expectedExceptionBase))) { return; }

            ConcurrentBag<IOperation> assertionBag = new ConcurrentBag<IOperation>();
            // The CustomAssertions setting of a file, read once per test method instead of once per invocation
            var customAssertionsPerFile = new ConcurrentDictionary<SyntaxTree, List<string>>();

            context.RegisterOperationAction(CollectAssertionsAndHelperAssertions(assertionSymbols, assertionBag, customAssertionsPerFile, helpers),
                OperationKind.Invocation, OperationKind.DynamicInvocation, OperationKind.MethodReference, OperationKind.Invalid);
            context.RegisterSymbolEndAction(AnalyzeAssertions(assertionBag));
        }
        /// <summary>
        /// True if the method has an attribute that is, or derives from, ExpectedExceptionBaseAttribute: the test passes when the
        /// exception is thrown, which is what such a test checks. Only the attributes of the method itself are looked at.
        /// </summary>
        private static bool ExpectsAnException(IMethodSymbol method, INamedTypeSymbol expectedExceptionBase)
        {
            if (expectedExceptionBase == null) { return false; }

            foreach (var attribute in method.GetAttributes())
            {
                for (var type = attribute.AttributeClass; type != null; type = type.BaseType)
                {
                    if (SymbolEqualityComparer.Default.Equals(type, expectedExceptionBase)) { return true; }
                }
            }
            return false;
        }

        /// <summary>
        /// Runs at the end of the test method: reports the test if it contains no assertion.
        /// </summary>
        private static Action<SymbolAnalysisContext> AnalyzeAssertions(ConcurrentBag<IOperation> methodBag)
        {
            return (SymbolAnalysisContext context) =>
            {
                if (methodBag.Count != 0) { return; }

                var diagnostic = Diagnostic.Create(Rule, context.Symbol.Locations[0], properties: TestUtils.MethodNameProperty(context), context.Symbol.Name);
                context.ReportDiagnostic(diagnostic);
            };
        }

        /// <summary>
        /// Returns an action that collects every operation of a test method that counts as an assertion, itself or because it uses a
        /// helper that has one, directly or through other helpers. The custom assertion names are read from the options of the file
        /// the call is in.
        /// </summary>
        private static Action<OperationAnalysisContext> CollectAssertionsAndHelperAssertions(HashSet<IMethodSymbol> assertionSymbols, ConcurrentBag<IOperation> methodBag,
            ConcurrentDictionary<SyntaxTree, List<string>> customAssertionsPerFile, HelperMethods helpers)
        {
            return (OperationAnalysisContext context) =>
            {
                // The setting is only read when a call is not one of the assertion methods and has no "assert" in its name
                bool IsAssertion(IOperation operation) => CountsAsAssertion(operation, assertionSymbols,
                    () => TestUtils.GetOptionsOfFile(context.Options, operation.Syntax.SyntaxTree, customAssertionsPerFile, GetCustomAssertionsFromOptions));

                if (IsAssertion(context.Operation))
                {
                    methodBag.Add(context.Operation);
                    return;
                }

                // One assertion is enough: the helpers are only followed while none was found
                var used = HelperMethods.UsedMethod(context.Operation);
                if (used != null && methodBag.IsEmpty && helpers.Find(used, context.ContainingSymbol.ContainingType, IsAssertion) != null)
                {
                    methodBag.Add(context.Operation);
                }
            };
        }

        /// <summary>
        /// True for a call that counts as an assertion (see IsCountedAsAssertion), for an assertion method that is passed on (as in
        /// <c>items.ForEach(Assert.IsNotNull)</c>), and for a call that does not bind.
        /// </summary>
        private static bool CountsAsAssertion(IOperation operation, HashSet<IMethodSymbol> assertionSymbols, Func<List<string>> customAssertionNames)
        {
            var used = HelperMethods.UsedMethod(operation);
            if (used != null) { return IsCountedAsAssertion(assertionSymbols, used, customAssertionNames); }

            if (operation is IDynamicInvocationOperation dynamicInvocation)
            {
                // The overload is only known at run time: the call is judged by the type it is called on (when there is one) and the name
                var calledOn = (dynamicInvocation.Operation as IDynamicMemberReferenceOperation)?.ContainingType;
                return TestUtils.IsDynamicAssertionCall(dynamicInvocation, assertionSymbols)
                    || NameCountsAsAssertion(TestUtils.DynamicInvocationName(dynamicInvocation), calledOn, customAssertionNames);
            }

            // A call that does not bind (an unknown name or argument, code that is being typed) is not known to be anything but an
            // assertion: the test is not reported for it. Which call it is cannot be told without a target method.
            return operation is IInvalidOperation && operation.Syntax is InvocationExpressionSyntax;
        }
        /// <summary>
        /// The entries of the comma separated CustomAssertions setting (CLI config or .editorconfig), trimmed; an empty list if it
        /// is not set. Empty entries are kept (a blank value or a trailing comma gives <c>""</c>), but they never match a method name.
        /// </summary>
        private static List<string> GetCustomAssertionsFromOptions(AnalyzerConfigOptions fileOptions)
        {
            var customAssertionNames = SettingSingleton.GetSettings(fileOptions, "dotnet_diagnostic.UnknownTest.CustomAssertions");


            var CustomAssertions = new List<string>();
            if (customAssertionNames != null)
            {
                foreach (var filename in customAssertionNames.Split(','))
                {
                    CustomAssertions.Add(filename.Trim());
                }
            }

            return CustomAssertions;
        }

        /// <summary>
        /// A call counts as an assertion if it is one of the Assert, StringAssert or CollectionAssert methods named in
        /// AssertionMethodNames, if its name contains "assert" in any case (so helper assertion methods count) unless the method is
        /// declared in the System namespace (<c>Debug.Assert</c> and <c>Trace.Assert</c> are no test assertions), or if its name is
        /// listed in CustomAssertions (in any case; that is the user's word, so it counts for a System method too).
        /// </summary>
        private static bool IsCountedAsAssertion(HashSet<IMethodSymbol> assertionSymbols, IMethodSymbol calledMethod, Func<List<string>> customAssertionNames)
        {
            return TestUtils.MethodIsInList(calledMethod, assertionSymbols)
                || (!TestUtils.IsSystemMethod(calledMethod) && NameContainsAssert(calledMethod.Name))
                || IsListedInCustomAssertions(calledMethod.Name, customAssertionNames);
        }

        /// <summary>
        /// The same for a call that is bound at run time, which has no method: the name, and the type it is called on, if there is one
        /// (<c>Debug.Assert(d)</c> has, <c>d.AssertValid()</c> has not). False for a null name.
        /// </summary>
        private static bool NameCountsAsAssertion(string name, ITypeSymbol calledOn, Func<List<string>> customAssertionNames)
        {
            return (!TestUtils.IsSystemMethod(calledOn) && NameContainsAssert(name)) || IsListedInCustomAssertions(name, customAssertionNames);
        }

        private static bool NameContainsAssert(string name)
        {
            return name != null && name.IndexOf("assert", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// True if the name is one of the CustomAssertions entries, compared without regard to case like the other settings (the
        /// keys, the severities, IgnoredFiles). The setting is only read when the name is not null.
        /// </summary>
        private static bool IsListedInCustomAssertions(string name, Func<List<string>> customAssertionNames)
        {
            return name != null && customAssertionNames().Contains(name, StringComparer.OrdinalIgnoreCase);
        }
    }
}
