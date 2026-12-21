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
        private const string AssertType = "Microsoft.VisualStudio.TestTools.UnitTesting.Assert";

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
            if (!(invocation.Expression is MemberAccessExpressionSyntax) && !(invocation.Expression is SimpleNameSyntax)) { return; }

            // The fix is only offered where it can be written: see FailCall.
            var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
            var failCall = FailCall(semanticModel, invocation, context.CancellationToken);
            if (failCall == null) { return; }

            // Register a code action that will invoke the fix.
            context.RegisterCodeFix(
                CodeAction.Create(
                    title: CodeFixResources.CodeFixTitle,
                    createChangedDocument: c => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(invocation, failCall))),
                    equivalenceKey: nameof(CodeFixResources.CodeFixTitle)),
                diagnostic);
        }

        /// <summary>
        /// Turns <c>X.IsTrue(false, ...)</c> or <c>X.AreNotEqual(a, a, ...)</c> into <c>X.Fail(...)</c>: the method name is replaced and
        /// every argument but the message and its format arguments is removed (the condition, or the two compared values and whatever
        /// else the overload takes: a delta, <c>ignoreCase</c>, a comparer), whatever its position (it can be named and written after
        /// the message). Everything else stays as written: the receiver (<c>Assert</c>, an alias, a qualified name, or none with a using
        /// static) and the comments around the call. A <c>CollectionAssert</c> call has no <c>Fail</c>, so its receiver becomes
        /// <c>Assert</c>, which is only done where that is known to be right: <c>CollectionAssert.X</c> or <c>Namespace.CollectionAssert.X</c>
        /// when <c>Assert</c> means the MSTest type at that place. It is null (no fix is offered) for a <c>CollectionAssert</c> that is
        /// an alias or a using static, and when an argument cannot be found in the syntax.
        /// </summary>
        private static InvocationExpressionSyntax FailCall(SemanticModel semanticModel, InvocationExpressionSyntax assertion, CancellationToken cancellationToken)
        {
            var operation = semanticModel.GetOperation(assertion, cancellationToken) as IInvocationOperation;
            if (operation == null) { return null; }

            // The arguments to remove, by their place in the argument list. Only the explicit ones are in the syntax.
            var removed = ImmutableArray.CreateBuilder<int>();
            foreach (var argument in operation.Arguments.Where(a => a.ArgumentKind == ArgumentKind.Explicit && a.Parameter?.Name != "message" && a.Parameter?.Name != "parameters"))
            {
                var argumentSyntax = argument.Value.Syntax.AncestorsAndSelf().OfType<ArgumentSyntax>().FirstOrDefault();
                var index = argumentSyntax == null ? -1 : assertion.ArgumentList.Arguments.IndexOf(argumentSyntax);
                if (index < 0) { return null; }
                removed.Add(index);
            }
            if (removed.Count == 0) { return null; }

            var isAssert = operation.TargetMethod.ContainingType.ToDisplayString() == AssertType;
            ExpressionSyntax failMethod;
            if (assertion.Expression is MemberAccessExpressionSyntax memberAccess)
            {
                var receiver = isAssert ? memberAccess.Expression : AssertInPlaceOfCollectionAssert(semanticModel, memberAccess.Expression);
                if (receiver == null) { return null; }

                failMethod = memberAccess.WithExpression(receiver).WithName(IdentifierName("Fail").WithTriviaFrom(memberAccess.Name));
            }
            else
            {
                // Called through a using static: the Fail of the same type. A CollectionAssert has none, and Assert may not be imported.
                if (!isAssert) { return null; }

                failMethod = IdentifierName("Fail").WithTriviaFrom(assertion.Expression);
            }

            // from the last one, so that the places of the others stay the same
            var arguments = assertion.ArgumentList.Arguments;
            foreach (var index in removed.OrderByDescending(i => i)) { arguments = arguments.RemoveAt(index); }

            var newArguments = assertion.ArgumentList.WithArguments(arguments)
                .WithAdditionalAnnotations(Formatter.Annotation);

            return assertion.WithExpression(failMethod).WithArgumentList(newArguments);
        }

        /// <summary>
        /// The receiver <c>CollectionAssert</c> (or <c>Namespace.CollectionAssert</c>) written as <c>Assert</c> (<c>Namespace.Assert</c>),
        /// or null if the receiver is any other expression (an alias of the type: the name of <c>Assert</c> is not known there) or if the
        /// name <c>Assert</c> does not mean the MSTest type at that place (a class of the test that is called <c>Assert</c>, say).
        /// </summary>
        private static ExpressionSyntax AssertInPlaceOfCollectionAssert(SemanticModel semanticModel, ExpressionSyntax receiver)
        {
            if (receiver is MemberAccessExpressionSyntax qualified && qualified.Name.Identifier.ValueText == "CollectionAssert")
            {
                // Assert is in the same namespace as CollectionAssert, which the qualifier names.
                return qualified.WithName(IdentifierName("Assert").WithTriviaFrom(qualified.Name));
            }

            if (receiver is IdentifierNameSyntax identifier && identifier.Identifier.ValueText == "CollectionAssert")
            {
                var named = semanticModel.LookupNamespacesAndTypes(identifier.SpanStart, name: "Assert");
                if (named.Length == 1 && named[0].ToDisplayString() == AssertType)
                {
                    return IdentifierName("Assert").WithTriviaFrom(identifier);
                }
            }

            return null;
        }
    }
}