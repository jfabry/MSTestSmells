using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using System.Linq;


namespace TestSmells.Compendium.EmptyTest
{
    public class EmptyTestAnalyzer
    {
        public const string DiagnosticId = "EmptyTest";

        //Defining localized names and info for the diagnostic
        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        /// <summary>
        /// Reports a test method whose block body does nothing: it has no statements, or only statements that do nothing (see
        /// <see cref="DoesNothing"/>).
        /// </summary>
        internal static void AnalyzeMethodBodyOperation(OperationAnalysisContext context)
        {
            var body = (IMethodBodyOperation)context.Operation;
            // A method with an expression body (`=> ...`) has no block body and is never empty.
            if (body.BlockBody is { } block && DoesNothing(block))
            {
                var methodSymbol = context.ContainingSymbol;
                var diagnostic = Diagnostic.Create(Rule, methodSymbol.Locations.First(), properties: TestUtils.MethodNameProperty(context), methodSymbol.Name);
                context.ReportDiagnostic(diagnostic);
            }
        }

        /// <summary>
        /// Whether running the operation has no effect: an empty statement (`;`), a bare `return;`, a local that is declared without
        /// an initializer or with a constant one (`int x = 0;`), or a block in which every statement is like that, which includes the
        /// block of the method itself, however deeply nested. Anything else (a call, an assignment, a local whose initializer is not a
        /// constant, a local function, ...) counts as doing something.
        /// </summary>
        private static bool DoesNothing(IOperation operation)
        {
            switch (operation)
            {
                case IBlockOperation block:
                    return block.Operations.All(DoesNothing);
                case IEmptyOperation _:
                    return true;
                case IReturnOperation returnOperation:
                    // `yield return` and `yield break` are returns too, and are not nothing.
                    return returnOperation.Kind == OperationKind.Return && returnOperation.ReturnedValue == null;
                case IVariableDeclarationGroupOperation group:
                    return group.Declarations.All(declaration => declaration.Initializer == null
                        && declaration.Declarators.All(declarator => declarator.Initializer == null || declarator.Initializer.Value.ConstantValue.HasValue));
                default:
                    return false;
            }
        }
    }
}