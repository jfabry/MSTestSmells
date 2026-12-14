using Microsoft.CodeAnalysis;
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
        /// During the analysis of a test method, collects the invocations that count as assertions (see IsCountedAsAssertion),
        /// including calls with a dynamic argument; the verdict is given when the method ends.
        /// </summary>
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, HashSet<IMethodSymbol> assertionSymbols)
        {
            ConcurrentBag<IOperation> assertionBag = new ConcurrentBag<IOperation>();
            // The CustomAssertions setting of the file, read once per test method instead of once per invocation
            var customAssertionsPerFile = new ConcurrentDictionary<SyntaxTree, List<string>>();

            context.RegisterOperationAction(CollectAssertionsAndHelperAssertions(assertionSymbols, assertionBag, customAssertionsPerFile), OperationKind.Invocation, OperationKind.DynamicInvocation);
            context.RegisterSymbolEndAction(AnalyzeAssertions(assertionBag));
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
        /// Returns an action that collects every invocation that counts as an assertion. The custom assertion names are read from
        /// the options of the file the invocation is in.
        /// </summary>
        private static Action<OperationAnalysisContext> CollectAssertionsAndHelperAssertions(HashSet<IMethodSymbol> assertionSymbols, ConcurrentBag<IOperation> methodBag, ConcurrentDictionary<SyntaxTree, List<string>> customAssertionsPerFile)
        {
            return (OperationAnalysisContext context) =>
            {
                // Only read when the call is not one of the assertion methods and has no "assert" in its name
                Func<List<string>> customAssertionNames = () => TestUtils.GetOptionsOfFile(context, customAssertionsPerFile, GetCustomAssertionsFromOptions);


                if (context.Operation is IInvocationOperation invocation)
                {
                    if (IsCountedAsAssertion(assertionSymbols, invocation.TargetMethod, customAssertionNames))
                    {
                        methodBag.Add(invocation);
                    }
                }
                else if (context.Operation is IDynamicInvocationOperation dynamicInvocation)
                {
                    // The overload is only known at run time: the call is judged by the type and the name
                    if (TestUtils.IsDynamicAssertionCall(dynamicInvocation, assertionSymbols)
                        || NameCountsAsAssertion(TestUtils.DynamicInvocationName(dynamicInvocation), customAssertionNames))
                    {
                        methodBag.Add(dynamicInvocation);
                    }
                }
            };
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
        /// AssertionMethodNames, if its name contains "assert" in any case (so helper assertion methods count) or if its name is
        /// listed in CustomAssertions.
        /// </summary>
        private static bool IsCountedAsAssertion(HashSet<IMethodSymbol> assertionSymbols, IMethodSymbol calledMethod, Func<List<string>> customAssertionNames)
        {
            return TestUtils.MethodIsInList(calledMethod, assertionSymbols) || NameCountsAsAssertion(calledMethod.Name, customAssertionNames);
        }

        /// <summary>
        /// True if the name contains "assert" in any case or is listed in CustomAssertions; false for a null name.
        /// </summary>
        private static bool NameCountsAsAssertion(string name, Func<List<string>> customAssertionNames)
        {
            return name != null && (name.ToLower().Contains("assert") || customAssertionNames().Contains(name));
        }
    }
}
