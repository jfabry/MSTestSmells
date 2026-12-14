using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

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
        /// with a dynamic argument is collected too (see <see cref="TestUtils.CollectAssertions"/>) and compared by its syntax like
        /// the others.
        /// </summary>
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, IEnumerable<IMethodSymbol> assertionSymbols)
        {
            ConcurrentBag<IOperation> assertionBag = new ConcurrentBag<IOperation>();

            context.RegisterOperationAction(TestUtils.CollectAssertions(assertionSymbols, assertionBag), OperationKind.Invocation, OperationKind.DynamicInvocation);
            context.RegisterSymbolEndAction(AnalyzeAssertions(assertionBag));
        }

        /// <summary>
        /// Runs at the end of the test method: groups assertions with equivalent syntax and reports every group of two or more
        /// at the group's first assertion, in source order. The message lists the line numbers; the additional locations are the
        /// test method, then the group.
        /// </summary>
        private static Action<SymbolAnalysisContext> AnalyzeAssertions(ConcurrentBag<IOperation> assertionBag)
        {
            return (context) =>
            {
                if (assertionBag.Count == 0) return;

                var assertions = assertionBag.OrderBy(a => a.Syntax.SpanStart).ToArray();

                var similarInvocations = new List<List<IOperation>>
                {
                    new List<IOperation> { assertions.First() }
                };

                foreach (var assert in assertions.Skip(1))
                {
                    var duplicateList = similarInvocations.FirstOrDefault(group => AreSimilarInvocations(assert, group.First()));
                    if (duplicateList != null)
                    {
                        duplicateList.Add(assert);
                    }
                    else
                    {
                        similarInvocations.Add(new List<IOperation> { assert });
                    }
                }

                if (similarInvocations.Count == assertions.Count()) { return; }
                var testLocation = context.Symbol.Locations.First();
                var duplicateInvocations = similarInvocations.Where(l => l.Count > 1);
                foreach (var assertionGroup in duplicateInvocations)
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
        /// Two assertions are duplicates when their syntax is equivalent: the same code, ignoring whitespace and comments. The
        /// comparison includes the bodies of lambdas and anonymous methods, so assertions that differ only there are not duplicates.
        /// </summary>
        private static bool AreSimilarInvocations(IOperation invocation1, IOperation invocation2)
        {
            return invocation1.Syntax.IsEquivalentTo(invocation2.Syntax, topLevel: false);
        }

    }
}
