using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace TestSmells.Compendium.DuplicateAssert
{

    public class DuplicateAssertAnalyzer
    {
        public const string DiagnosticId = "DuplicateAssert";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        /// <summary>
        /// Collects the assertions of the test method while it is analyzed and compares them when the method ends. An assertion
        /// with a dynamic argument is collected too (see <see cref="TestUtils.CollectAssertions"/>) and compared by its source
        /// tokens; the others are compared by what they bind to (see <see cref="AssertionKey"/>).
        /// </summary>
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, HashSet<IMethodSymbol> assertionSymbols)
        {
            ConcurrentBag<IOperation> assertionBag = new ConcurrentBag<IOperation>();

            context.RegisterOperationAction(TestUtils.CollectAssertions(assertionSymbols, assertionBag), OperationKind.Invocation, OperationKind.DynamicInvocation);
            context.RegisterSymbolEndAction(AnalyzeAssertions(assertionBag));
        }

        /// <summary>
        /// Runs at the end of the test method: groups the assertions that check the same condition (see <see cref="AssertionKey"/>) and
        /// reports every group of two or more at the group's first assertion, in source order. The message lists the line numbers;
        /// the additional locations are the test method, then the group. <c>Assert.Fail</c> and <c>Assert.Inconclusive</c> are left
        /// out (they check no condition), and so are the assertions inside a duplicate assertion, such as in the lambdas of two
        /// identical <c>ThrowsException</c> calls: they are part of that duplicate, reporting them too says nothing new.
        /// </summary>
        private static Action<SymbolAnalysisContext> AnalyzeAssertions(ConcurrentBag<IOperation> assertionBag)
        {
            return (context) =>
            {
                var assertions = assertionBag.Where(assertion => !IsUnconditional(assertion)).OrderBy(a => a.Syntax.SpanStart).ToList();
                if (assertions.Count < 2) return;

                var keys = new OperationKey();
                var duplicateGroups = FindDuplicates(assertions, keys);
                if (duplicateGroups.Count == 0) { return; }

                var duplicateSpans = duplicateGroups.SelectMany(group => group).Select(assertion => assertion.Syntax.Span).ToList();
                var inside = assertions.Where(a => duplicateSpans.Any(span => span != a.Syntax.Span && span.Contains(a.Syntax.Span))).ToList();
                if (inside.Count > 0)
                {
                    duplicateGroups = FindDuplicates(assertions.Except(inside).ToList(), keys);
                }

                var testLocation = context.Symbol.Locations.First();
                foreach (var assertionGroup in duplicateGroups)
                {

                    var locations = new List<Location>(from o in assertionGroup select o.Syntax.GetLocation());
                    var diagnosticLocation = locations.First();

                    var linesMessage = string.Join(", ", locations.Select(loc => loc.GetMappedLineSpan().Span.Start.Line + 1));

                    locations.Insert(0, testLocation);

                    var diagnostic = Diagnostic.Create(Rule, diagnosticLocation, locations, properties: TestUtils.MethodNameProperty(context), context.Symbol.Name, linesMessage);
                    context.ReportDiagnostic(diagnostic);

                }

            };
        }

        /// <summary>
        /// The groups of two or more assertions with the same <see cref="AssertionKey"/>, each in source order, the groups in the order
        /// of their first assertion. One pass over the assertions: a dictionary on the key, not a comparison of every pair.
        /// </summary>
        private static List<List<IOperation>> FindDuplicates(List<IOperation> assertions, OperationKey keys)
        {
            var groupOfKey = new Dictionary<string, List<IOperation>>();
            var groups = new List<List<IOperation>>();
            foreach (var assertion in assertions)
            {
                var key = AssertionKey(assertion, keys);
                if (!groupOfKey.TryGetValue(key, out var group))
                {
                    group = new List<IOperation>();
                    groupOfKey.Add(key, group);
                    groups.Add(group);
                }
                group.Add(assertion);
            }
            return groups.Where(group => group.Count > 1).ToList();
        }

        /// <summary>
        /// Two assertions check the same condition when they call the same assertion method with equivalent arguments, as
        /// <see cref="OperationKey"/> compares them (by what they bind to, not by how they are written). The <c>message</c> and the
        /// <c>parameters</c> of its format do not matter: <c>IsNotNull(x)</c> and <c>IsNotNull(x, "x is null")</c> check the same
        /// thing. Every other argument does, by the name of its parameter, and so do the type arguments: <c>AreEqual(a, b)</c> and
        /// <c>AreEqual(a, b, ignoreCase: true)</c> are different assertions, because the second one has an <c>ignoreCase</c> argument
        /// and the first one has none. A call with a dynamic argument has no overload, so it is compared by its source tokens,
        /// message included.
        /// </summary>
        private static string AssertionKey(IOperation assertion, OperationKey keys)
        {
            if (!(assertion is IInvocationOperation invocation))
            {
                return "dynamic:" + keys.OfTokens(assertion.Syntax);
            }

            var key = new StringBuilder("assertion:");
            keys.AppendSymbol(key, invocation.TargetMethod.ContainingType);
            key.Append('.').Append(invocation.TargetMethod.Name);
            foreach (var typeArgument in invocation.TargetMethod.TypeArguments)
            {
                key.Append('<');
                keys.AppendSymbol(key, typeArgument);
            }
            foreach (var argument in invocation.Arguments.Where(a => a.Parameter != null && a.Parameter.Name != "message" && a.Parameter.Name != "parameters"))
            {
                key.Append(';').Append(argument.Parameter.Name).Append('=').Append(keys.Of(argument.Value));
            }
            return key.ToString();
        }

        /// <summary>
        /// True for <c>Assert.Fail</c> and <c>Assert.Inconclusive</c>: they fail or skip the test whatever happens, so they check no
        /// condition that could be checked twice.
        /// </summary>
        private static bool IsUnconditional(IOperation assertion)
        {
            var name = assertion is IDynamicInvocationOperation dynamic ? TestUtils.DynamicInvocationName(dynamic) : (assertion as IInvocationOperation)?.TargetMethod.Name;
            return name == "Fail" || name == "Inconclusive";
        }

    }
}
