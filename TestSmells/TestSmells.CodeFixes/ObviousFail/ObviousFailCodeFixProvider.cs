using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Formatting;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TestSmells.Compendium.ObviousFail;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace TestSmells.ObviousFail
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(ObviousFailCodeFixProvider)), Shared]
    public class ObviousFailCodeFixProvider : CodeFixProvider
    {
        public sealed override ImmutableArray<string> FixableDiagnosticIds
        {
            get { return ImmutableArray.Create(ObviousFailAnalyzer.DiagnosticId); }
        }

        public sealed override FixAllProvider GetFixAllProvider()
        {
            return WellKnownFixAllProviders.BatchFixer;
        }

        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

            var diagnostic = context.Diagnostics.First();
            var diagnosticSpan = diagnostic.Location.SourceSpan;

            // Find the assertion identified by the diagnostic.
            var invocation = root.FindToken(diagnosticSpan.Start).Parent.AncestorsAndSelf().OfType<InvocationExpressionSyntax>().First();

            // The fix renames the assertion where it is written: Assert.IsTrue, Alias.IsTrue, a qualified name, or IsTrue with a using static.
            // (Any other expression cannot call a method group in C#, so this is only a guard.)
            if (!(invocation.Expression is MemberAccessExpressionSyntax) && !(invocation.Expression is IdentifierNameSyntax)) { return; }

            // Register a code action that will invoke the fix.
            context.RegisterCodeFix(
                CodeAction.Create(
                    title: CodeFixResources.CodeFixTitle,
                    createChangedDocument: c => ReplaceWithFail(context.Document, invocation, root, c),
                    equivalenceKey: nameof(CodeFixResources.CodeFixTitle)),
                diagnostic);
        }

        /// <summary>
        /// Turns <c>X.IsTrue(false, ...)</c> into <c>X.Fail(...)</c>: the method name is replaced and the <c>condition</c> argument is
        /// removed, whatever its position (it can be named and written after the message). Everything else stays as written: the
        /// receiver (<c>Assert</c>, an alias, a qualified name, or none with a using static) and the comments around the call.
        /// </summary>
        private async Task<Document> ReplaceWithFail(Document document, InvocationExpressionSyntax assertion, SyntaxNode root, CancellationToken cancellationToken)
        {
            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            var conditionArgument = (semanticModel.GetOperation(assertion, cancellationToken) as IInvocationOperation)?.Arguments
                .FirstOrDefault(a => a.Parameter?.Name == "condition")?.Value.Syntax
                .AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault();
            if (conditionArgument == null || !assertion.ArgumentList.Arguments.Contains(conditionArgument)) { return document; }

            ExpressionSyntax failMethod = assertion.Expression is MemberAccessExpressionSyntax memberAccess
                ? (ExpressionSyntax)memberAccess.WithName(IdentifierName("Fail").WithTriviaFrom(memberAccess.Name))
                : IdentifierName("Fail").WithTriviaFrom(assertion.Expression);

            var newArguments = assertion.ArgumentList.WithArguments(assertion.ArgumentList.Arguments.Remove(conditionArgument))
                .WithAdditionalAnnotations(Formatter.Annotation);

            var failCall = assertion.WithExpression(failMethod).WithArgumentList(newArguments);

            return document.WithSyntaxRoot(root.ReplaceNode(assertion, failCall));
        }    }
}
