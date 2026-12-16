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
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, HashSet<IMethodSymbol> assertionSymbols)
        {
            ConcurrentBag<IOperation> assertionBag = new ConcurrentBag<IOperation>();

            context.RegisterOperationAction(TestUtils.CollectAssertions(assertionSymbols, assertionBag), OperationKind.Invocation, OperationKind.DynamicInvocation);
            context.RegisterSymbolEndAction(AnalyzeAssertions(assertionBag));
        }

        /// <summary>
        /// Runs at the end of the test method: if it has more than one assertion, reports every assertion without a message (see
        /// <see cref="HasMessage"/>). An assertion with a dynamic argument counts towards the number of assertions, but is never
        /// reported: its overload is only known at run time, so there is no telling whether it takes a message.
        /// </summary>
        internal static Action<SymbolAnalysisContext> AnalyzeAssertions(ConcurrentBag<IOperation> assertionInvocations)

        {
            return (SymbolAnalysisContext context) =>
            {
                if (assertionInvocations.Count() <= 1) { return; }

                var smellyAssertions = assertionInvocations.OfType<IInvocationOperation>().Where(invocation => !HasMessage(invocation));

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
        /// True if the call gives the assertion a message: it passes the parameter named "message" (wherever that is in the
        /// overload: the <c>StringAssert</c> overloads with a <c>StringComparison</c> have it before that), and the message is not
        /// empty (see <see cref="IsEmptyMessage"/>).
        /// </summary>
        internal static bool HasMessage(IInvocationOperation invocation)
        {
            foreach (var argument in invocation.Arguments)
            {
                if (argument.Parameter?.Name != "message") { continue; }

                // An optional message that the call leaves out is filled in by the compiler: it is not a message
                return argument.ArgumentKind == ArgumentKind.Explicit && !IsEmptyMessage(argument.Value);
            }
            return false;
        }

        /// <summary>
        /// True if the message is a constant that says nothing: null, empty or only white space (<c>string.Empty</c> is not a constant,
        /// so it is recognized by name). A message that is only known at run time counts as a real one.
        /// </summary>
        private static bool IsEmptyMessage(IOperation message)
        {
            if (message.ConstantValue.HasValue)
            {
                return message.ConstantValue.Value is null || message.ConstantValue.Value is string text && string.IsNullOrWhiteSpace(text);
            }

            while (message is IConversionOperation conversion) { message = conversion.Operand; }
            return message is IFieldReferenceOperation field
                && field.Field.IsStatic
                && field.Field.Name == nameof(string.Empty)
                && field.Field.ContainingType.SpecialType == SpecialType.System_String;
        }

    }
}
