using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace TestSmells.Compendium.AssertionRoulette
{
    public class AssertionRouletteAnalyzer
    {
        public const string DiagnosticId = "AssertionRoulette";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        /// <summary>
        /// Collects the assertions of the test method while it is analyzed and judges them together when the method ends. An
        /// assertion with a dynamic argument is collected too (see <see cref="TestUtils.CollectAssertions"/>).
        /// </summary>
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, IEnumerable<IMethodSymbol> assertionSymbols)
        {
            ConcurrentBag<IOperation> assertionBag = new ConcurrentBag<IOperation>();

            context.RegisterOperationAction(TestUtils.CollectAssertions(assertionSymbols, assertionBag), OperationKind.Invocation, OperationKind.DynamicInvocation);
            context.RegisterSymbolEndAction(AnalyzeAssertions(assertionBag));
        }

        /// <summary>
        /// Runs at the end of the test method: if it has more than one assertion, reports every assertion without a message. An
        /// assertion with a dynamic argument counts towards the number of assertions, but is never reported: its overload is only
        /// known at run time, so there is no telling whether it takes a message.
        /// </summary>
        internal static Action<SymbolAnalysisContext> AnalyzeAssertions(ConcurrentBag<IOperation> assertionInvocations)

        {
            return (SymbolAnalysisContext context) =>
            {
                if (assertionInvocations.Count() <= 1) { return; }

                var smellyAssertions = assertionInvocations.OfType<IInvocationOperation>().Where(invocation => !IsMessageAssertion(invocation.TargetMethod));

                foreach (var assert in smellyAssertions)
                {
                    var invocationSyntax = assert.Syntax;
                    if (invocationSyntax.IsKind(SyntaxKind.InvocationExpression))
                    {
                        var diagnostic = Diagnostic.Create(Rule, invocationSyntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), assert.TargetMethod.Name);

                        context.ReportDiagnostic(diagnostic);
                    }
                }
            };
        }


        /// <summary>
        /// True if the assertion overload takes a message: a parameter named "message", either last or followed only by
        /// "parameters".
        /// </summary>
        private static bool IsMessageAssertion(IMethodSymbol method)
        {
            var args = method.OriginalDefinition.Parameters;
            if (args.Length == 0) { return false; }
            else if (args.Length == 1)
            {
                var lastArg = args[0];
                var lastArgName = lastArg.Name;
                return lastArgName == "message";
            }
            else
            {
                var lastArg = args[args.Length - 1];
                var lastArgName = lastArg.Name;
                var scndLastArg = args[args.Length - 2];
                var scndLastArgName = scndLastArg.Name;
                return lastArgName == "message" || scndLastArgName == "message" && lastArgName == "parameters";
            }

        }

    }
}
