using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TestSmells.Compendium.MagicNumber;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;



namespace TestSmells.MagicNumber

{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MagicNumberCodeFixProvider)), Shared]
    public class MagicNumberCodeFixProvider : CodeFixProvider
    {
        public sealed override ImmutableArray<string> FixableDiagnosticIds
        {
            get { return ImmutableArray.Create(MagicNumberAnalyzer.DiagnosticId); }
        }

        public sealed override FixAllProvider GetFixAllProvider()
        {
            // A document is fixed as a whole, so that the constants of a method get different names. The BatchFixer would compute
            // each fix on its own, and give the two numbers of x > 1 && x < 9 the same name.
            return FixAllProvider.Create((fixAllContext, document, diagnostics) => ExtractConstants(document, diagnostics, fixAllContext.CancellationToken));
        }

        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

            var diagnostic = context.Diagnostics.First();

            // Without a statement, as in an expression-bodied method, there is no place for the constant
            if (StatementToInsertBefore(FindNumber(root, diagnostic)) is null) { return; }

            // Register a code action that will invoke the fix.
            context.RegisterCodeFix(
                CodeAction.Create(
                    title: CodeFixResources.CodeFixTitle,
                    createChangedDocument: c => ExtractConstants(context.Document, ImmutableArray.Create(diagnostic), c),
                    equivalenceKey: nameof(CodeFixResources.CodeFixTitle)),
                diagnostic);
        }

        /// <summary>
        /// For each diagnostic, declares a constant with the number before the statement that has it, and writes the name of the
        /// constant where the number was.
        /// </summary>
        private static async Task<Document> ExtractConstants(Document document, ImmutableArray<Diagnostic> diagnostics, CancellationToken cancellationToken)
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
            var editor = new SyntaxEditor(root, document.Project.Solution.Services);
            var takenNames = new Dictionary<SyntaxNode, HashSet<string>>();

            foreach (var diagnostic in diagnostics.OrderBy(d => d.Location.SourceSpan.Start))
            {
                var number = FindNumber(root, diagnostic);
                var statement = StatementToInsertBefore(number);
                if (statement is null) { continue; }

                var name = UnusedName(diagnostic.Properties[MagicNumberAnalyzer.ConstantNameProperty], statement, takenNames);
                var constantName = Identifier(name).WithAdditionalAnnotations(RenameAnnotation.Create());
                var type = semanticModel.GetTypeInfo(number, cancellationToken).Type;

                var declaration = (LocalDeclarationStatementSyntax)editor.Generator.LocalDeclarationStatement(type, name, number.WithoutTrivia(), isConst: true);
                declaration = declaration.ReplaceToken(declaration.Declaration.Variables[0].Identifier, constantName);

                editor.InsertBefore(statement, declaration);
                // Only the number is replaced: an argument keeps its name, as a positional argument after a named one that is out of
                // order does not compile
                editor.ReplaceNode(number, IdentifierName(constantName).WithTriviaFrom(number));
            }

            return document.WithSyntaxRoot(editor.GetChangedRoot());
        }

        private static ExpressionSyntax FindNumber(SyntaxNode root, Diagnostic diagnostic)
        {
            // The diagnostic is on the number; an argument has the same span, the innermost node is the expression
            return (ExpressionSyntax)root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);
        }

        /// <summary>The closest statement around the number that another statement can be written before, or null.</summary>
        private static StatementSyntax StatementToInsertBefore(ExpressionSyntax number)
        {
            return number.Ancestors().OfType<StatementSyntax>()
                .FirstOrDefault(statement => statement.Parent is BlockSyntax || statement.Parent is SwitchSectionSyntax);
        }

        /// <summary>
        /// The name, or the first of name1, name2, ... that the method around the statement does not use, so that the new constant
        /// neither clashes with a declaration nor hides something that the method refers to. The name that is returned is taken too.
        /// </summary>
        private static string UnusedName(string name, StatementSyntax statement, Dictionary<SyntaxNode, HashSet<string>> takenNames)
        {
            var method = statement.FirstAncestorOrSelf<MemberDeclarationSyntax>();
            if (!takenNames.TryGetValue(method, out var taken))
            {
                // The name in a named argument (expected: 5) is the one of a parameter of the method that is called: no clash
                taken = new HashSet<string>(method.DescendantTokens()
                    .Where(token => token.IsKind(SyntaxKind.IdentifierToken) && !(token.Parent?.Parent is NameColonSyntax))
                    .Select(token => token.ValueText));
                takenNames.Add(method, taken);
            }

            var candidate = name;
            for (var suffix = 1; !taken.Add(candidate); suffix++) { candidate = name + suffix; }
            return candidate;
        }
    }
}
