using EnvDTE;
using Microsoft.VisualStudio.Shell;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using Document = Microsoft.CodeAnalysis.Document;
using EnvDTE80;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System;
using TestSmells.Compendium.AssertionRoulette;

namespace TestSmells.AssertionRoulette
{

    public class CustomOperation : CodeActionOperation
    {
        private readonly Func<CancellationToken, Document, Task> SelectText;
        private readonly Document ChangedDocument;

        public CustomOperation(Func<CancellationToken, Document, Task> action, Document changedDocument)
        {
            this.SelectText = action;
            ChangedDocument = changedDocument;
        }

        public override void Apply(Workspace workspace, CancellationToken cancellationToken)
        {
            // Fire and forget on purpose: selecting the inserted text must neither block nor fail applying the fix.
            _ = SelectTextSafelyAsync(cancellationToken);
        }

        private async Task SelectTextSafelyAsync(CancellationToken cancellationToken)
        {
            try
            {
                await SelectText(cancellationToken, ChangedDocument);
            }
            catch (Exception)
            {
                // Purely cosmetic (editor selection); an exception here must never reach the host process.
            }
        }
    }


    public class CustomCodeAction : CodeAction
    {
        private readonly Func<CancellationToken, Task<Document>> CreateChangedDocument;
        public override string EquivalenceKey { get; }
        public override string Title { get; }
        private readonly Func<CancellationToken, Document, Task> SelectText;



        public CustomCodeAction(string title, Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, Func<CancellationToken, Document, Task> selectText)
        {
            Title = title;
            CreateChangedDocument = createChangedDocument;
            EquivalenceKey = equivalenceKey;
            SelectText = selectText;
        }

        protected override async Task<Document> GetChangedDocumentAsync(CancellationToken cancellationToken)
        {
            return await CreateChangedDocument(cancellationToken);
        }
        protected override async Task<IEnumerable<CodeActionOperation>> ComputePreviewOperationsAsync(CancellationToken cancellationToken)
        {
            var changedDocument = await CreateChangedDocument(cancellationToken).ConfigureAwait(false);
            if (changedDocument == null)
                return null;

            return new CodeActionOperation[] { new ApplyChangesOperation(changedDocument.Project.Solution) };
        }

        protected override async Task<IEnumerable<CodeActionOperation>> ComputeOperationsAsync(CancellationToken cancellationToken)
        {
            var changedDocument = await CreateChangedDocument(cancellationToken).ConfigureAwait(false);
            if (changedDocument == null)
                return null;

            var selectionOperation = new CustomOperation(SelectText, changedDocument);


            return new CodeActionOperation[] { new ApplyChangesOperation(changedDocument.Project.Solution) ,  selectionOperation};
        }

    }


    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(AssertionRouletteCodeFixProvider)), Shared]
    public class AssertionRouletteCodeFixProvider : CodeFixProvider
    {

        [Import]
        internal SVsServiceProvider ServiceProvider { get; set; }
        private static DTE2 DTE;


        public sealed override ImmutableArray<string> FixableDiagnosticIds
        {
            get { return ImmutableArray.Create(AssertionRouletteAnalyzer.DiagnosticId); }
        }

        public sealed override FixAllProvider GetFixAllProvider()
        {
            // See https://github.com/dotnet/roslyn/blob/main/docs/analyzers/FixAllProvider.md for more information on Fix All Providers
            return WellKnownFixAllProviders.BatchFixer;
        }

        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

            // The diagnostic is reported at the invocation of the assertion
            var diagnostic = context.Diagnostics.First();
            var diagnosticSpan = diagnostic.Location.SourceSpan;

            var methodCall = (InvocationExpressionSyntax)root.FindNode(diagnosticSpan);

            // Register a code action that will invoke the fix.
            context.RegisterCodeFix(
                new CustomCodeAction(
                    title: CodeFixResources.CodeFixTitle,
                    createChangedDocument: (c) => AddMessageParameterAsync(context.Document, methodCall, c),
                    selectText: (c, doc) => SelectText(doc, c),
                    
                    equivalenceKey: nameof(CodeFixResources.CodeFixTitle)),
                diagnostic);
        }


        private async Task SelectText(Document document, CancellationToken cancellationToken)
        {
            if (DTE == null)
            {
                try
                {
                    DTE = Package.GetGlobalService(typeof(DTE)) as DTE2;
                }
                catch (System.Exception)
                {
                    DTE = null;
                    return;
                }
            }
            
            var root = await document.GetSyntaxRootAsync(cancellationToken);
            var changedMessage = root.DescendantNodesAndSelf()
            .Where(node => node.GetAnnotations("MessageArgument").Any()).FirstOrDefault();

            Location location = changedMessage.GetLocation();

            // Get the line and column information
            LinePosition startLinePosition = location.GetLineSpan().StartLinePosition;
            LinePosition endLinePosition = location.GetLineSpan().EndLinePosition;

            int startLine = startLinePosition.Line + 1; // Lines are zero-based, so we add 1 to get the 1-based line number
            // Characters are zero-based, so 1 is added to get the 1-based column number. The 2 more at the start, and the "- 1" that is
            // missing at the end, were set by commit e69d031 ("AssertionRoulette Fix Working Correctly"), which changed them from "+ 1"
            // and "- 1" and did not say why. Counted from the opening quote of the inserted literal, they make the selection start two
            // columns after it and end after the closing quote, which is not what the arithmetic would give for the text between the
            // quotes. The selection has not been looked at in the editor since the fix was reworked (see CLAUDE.md): if it is off by
            // a character or two, start here.
            int startColumn = startLinePosition.Character + 1 + 2;

            int endLine = endLinePosition.Line + 1;
            int endColumn = endLinePosition.Character + 1 ;

            if (DTE != null)
            {
                await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
                EnvDTE.TextDocument textDocument = DTE.ActiveDocument.Object("TextDocument") as EnvDTE.TextDocument;
                TextSelection textSelection = textDocument.Selection as TextSelection;

                textSelection.MoveToLineAndOffset(startLine, startColumn, false);
                textSelection.MoveToLineAndOffset(endLine, endColumn, true);
            }
        }

        /// <summary>
        /// Gives the assertion the placeholder message "TODO: message", for the user to replace with what the assertion checks
        /// (the fix cannot know that): fills it in when the call has an empty one, otherwise adds the argument where the overload
        /// with a message has it (before the StringComparison for the StringAssert overloads that have one), by name when the call
        /// uses named arguments.
        /// </summary>
        private async Task<Document> AddMessageParameterAsync(Document document, InvocationExpressionSyntax invocation, CancellationToken cancellationToken)
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken);
            var semanticModel = await document.GetSemanticModelAsync(cancellationToken);
            var operation = semanticModel?.GetOperation(invocation, cancellationToken) as IInvocationOperation;

            // The annotation marks the text that SelectText selects in the editor
            var message = LiteralExpression(
                                SyntaxKind.StringLiteralExpression,
                                Literal("TODO: message")).WithAdditionalAnnotations(new SyntaxAnnotation("MessageArgument"));

            var arguments = invocation.ArgumentList.Arguments;
            ArgumentSyntax emptyMessage = FindMessageArgument(operation, arguments);

            InvocationExpressionSyntax newInvocation;
            if (emptyMessage != null)
            {
                // The analyzer reports an empty message as no message: a second one would not compile
                newInvocation = invocation.ReplaceNode(emptyMessage, emptyMessage.WithExpression(message.WithTriviaFrom(emptyMessage.Expression)));
            }
            else
            {
                // A positional argument after named ones that are out of order is an error, a named one never is
                bool named = arguments.Any(argument => argument.NameColon != null);
                var newArgument = named ? Argument(NameColon("message"), default(SyntaxToken), message) : Argument(message);
                int index = named ? arguments.Count : MessageIndex(operation, arguments.Count);
                newInvocation = invocation.WithArgumentList(invocation.ArgumentList.WithArguments(arguments.Insert(index, newArgument)));
            }

            return document.WithSyntaxRoot(root.ReplaceNode(invocation, newInvocation));
        }

        /// <summary>The argument the call passes as "message", or null if it passes none.</summary>
        private static ArgumentSyntax FindMessageArgument(IInvocationOperation operation, SeparatedSyntaxList<ArgumentSyntax> arguments)
        {
            var messageArgument = operation?.Arguments.FirstOrDefault(argument => argument.Parameter?.Name == "message" && argument.ArgumentKind == ArgumentKind.Explicit);
            var syntax = messageArgument?.Syntax.FirstAncestorOrSelf<ArgumentSyntax>();
            return syntax != null && arguments.Contains(syntax) ? syntax : null;
        }

        /// <summary>
        /// Where the message goes in the call: the position of the "message" parameter in the overload that is the called one plus a
        /// message, or the end if there is no such overload. In nearly all of them it is the end; only the StringAssert overloads that
        /// end with a StringComparison have it before that.
        /// </summary>
        private static int MessageIndex(IInvocationOperation operation, int argumentCount)
        {
            if (operation == null) { return argumentCount; }

            var called = operation.TargetMethod.OriginalDefinition;
            foreach (var overload in called.ContainingType.GetMembers(called.Name).OfType<IMethodSymbol>())
            {
                int messageIndex = overload.Parameters.Select(parameter => parameter.Name).ToList().IndexOf("message");
                if (messageIndex < 0 || overload.TypeParameters.Length != called.TypeParameters.Length) { continue; }

                // Same parameters as the called one, leaving out the message and the "params" that may follow it
                var others = overload.Parameters.Where((parameter, i) => i != messageIndex && !(parameter.IsParams && parameter.Name == "parameters")).ToList();
                if (others.Count == called.Parameters.Length
                    && others.Select(parameter => parameter.Type.ToDisplayString()).SequenceEqual(called.Parameters.Select(parameter => parameter.Type.ToDisplayString())))
                {
                    return Math.Min(messageIndex, argumentCount);
                }
            }
            return argumentCount;
        }
    }
}
