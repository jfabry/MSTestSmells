using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;


namespace TestSmells.Compendium.ExceptionHandling
{
    public class ExceptionHandlingAnalyzer
    {
        public const string DiagnosticId = "ExceptionHandling";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);

        /// <summary>
        /// The symbols that the analyzer needs, looked up once per compilation: the <c>ThrowsException</c> assertions, whose action is
        /// meant to throw, and <c>NotImplementedException</c>, the placeholder that the code fix of EmptyTest writes. A type or
        /// method that is missing from the compilation just leaves nothing to recognize. <c>NotImplementedException</c> is looked up
        /// by all its definitions (a project can reference it from more than one assembly).
        /// </summary>
        internal sealed class Symbols
        {
            private readonly HashSet<IMethodSymbol> throwsExceptionAssertions;
            private readonly HashSet<INamedTypeSymbol> notImplementedException;

            public Symbols(Compilation compilation)
            {
                throwsExceptionAssertions = TestUtils.GetAssertionMethodSymbols(compilation, new[] { "ThrowsException", "ThrowsExceptionAsync" });
                notImplementedException = new HashSet<INamedTypeSymbol>(compilation.GetTypesByMetadataName("System.NotImplementedException"), SymbolEqualityComparer.Default);
            }

            /// <summary>
            /// True for <c>throw new NotImplementedException()</c> (any constructor), or a throw of anything else of that type.
            /// </summary>
            public bool IsNotImplementedException(IThrowOperation throwOperation)
            {
                var thrown = throwOperation.Exception;
                while (thrown is IConversionOperation { IsImplicit: true } conversion) { thrown = conversion.Operand; }
                return thrown?.Type is INamedTypeSymbol type && notImplementedException.Contains(type);
            }

            /// <summary>
            /// True if the throw is in a lambda that is the action argument of <c>Assert.ThrowsException</c> or
            /// <c>ThrowsExceptionAsync</c>, however deeply nested in that lambda.
            /// </summary>
            public bool IsInThrowsExceptionAction(IThrowOperation throwOperation)
            {
                if (throwsExceptionAssertions.Count == 0) { return false; }
                for (var operation = throwOperation.Parent; operation != null; operation = operation.Parent)
                {
                    if (operation is IAnonymousFunctionOperation
                        && operation.Parent is IDelegateCreationOperation { Parent: IArgumentOperation { Parent: IInvocationOperation invocation } }
                        && TestUtils.MethodIsInList(invocation.TargetMethod, throwsExceptionAssertions))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Reports the throw statements and expressions in the test method, and its try statements that have a catch. Not reported:
        /// a try with only a finally (it cleans up, it does not handle an exception), a throw that is in the action of
        /// <c>Assert.ThrowsException</c> (what the smell asks for instead), and <c>throw new NotImplementedException()</c> (a placeholder).
        /// </summary>
        internal static void RegisterOperationActions(SymbolStartAnalysisContext symbolStartContext, Symbols symbols)
        {
            symbolStartContext.RegisterOperationAction(AnalyzeThrow(symbols), OperationKind.Throw);
            symbolStartContext.RegisterOperationAction(AnalyzeTry, OperationKind.Try);
        }

        private static Action<OperationAnalysisContext> AnalyzeThrow(Symbols symbols)
        {
            return (context) =>
            {
                var throwOperation = (IThrowOperation)context.Operation;
                if (symbols.IsNotImplementedException(throwOperation) || symbols.IsInThrowsExceptionAction(throwOperation)) { return; }
                Report(context, "throws an exception");
            };
        }

        private static void AnalyzeTry(OperationAnalysisContext context)
        {
            if (((ITryOperation)context.Operation).Catches.IsEmpty) { return; }
            Report(context, "handles exceptions");
        }

        /// <summary>
        /// Reports the operation the context is for. description is the phrase used in the message.
        /// </summary>
        private static void Report(OperationAnalysisContext context, string description)
        {
            var diagnostic = Diagnostic.Create(Rule, context.Operation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), context.ContainingSymbol.Name, description);
            context.ReportDiagnostic(diagnostic);
        }

    }
}
