using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace TestSmells
{
    /// <summary>
    /// Follows the helpers of a test: the methods with code of its class and of the base classes of it. A local function is not a
    /// helper of its own, because its code is part of the method that declares it. Neither is a method of another class, and a base
    /// class in another project of the solution is not followed, because this compilation cannot read its code. One instance serves
    /// a whole compilation, so that the code of a helper is read once.
    /// </summary>
    internal sealed class HelperMethods
    {
        private readonly Compilation compilation;

        // The calls in the code of each helper that was read
        private readonly ConcurrentDictionary<IMethodSymbol, ImmutableArray<IOperation>> calls =
            new ConcurrentDictionary<IMethodSymbol, ImmutableArray<IOperation>>(SymbolEqualityComparer.Default);

        public HelperMethods(Compilation compilation)
        {
            this.compilation = compilation;
        }

        /// <summary>The method that an operation calls or passes on, or null.</summary>
        public static IMethodSymbol UsedMethod(IOperation operation)
        {
            switch (operation)
            {
                case IInvocationOperation invocation: return invocation.TargetMethod;
                case IMethodReferenceOperation reference: return reference.Method;
                default: return null;
            }
        }

        /// <summary>
        /// The first operation that <paramref name="wanted"/> accepts in the code of <paramref name="method"/>, a helper of
        /// <paramref name="testClass"/>, or in the helpers that it uses, the nearest ones first; null if the method is not a helper or
        /// there is no such operation. The operations looked at are the calls, the method references, the calls with a dynamic
        /// argument and the code that does not bind.
        /// </summary>
        public IOperation Find(IMethodSymbol method, INamedTypeSymbol testClass, Func<IOperation, bool> wanted)
        {
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            var pending = new Queue<IMethodSymbol>();
            pending.Enqueue(method);
            while (pending.Count > 0)
            {
                var helper = pending.Dequeue().OriginalDefinition;
                if (!IsHelper(helper, testClass) || !seen.Add(helper)) { continue; }

                foreach (var operation in calls.GetOrAdd(helper, ReadCalls))
                {
                    if (wanted(operation)) { return operation; }

                    var used = UsedMethod(operation);
                    if (used != null) { pending.Enqueue(used); }
                }
            }
            return null;
        }

        private static bool IsHelper(IMethodSymbol method, INamedTypeSymbol testClass)
        {
            if (method.MethodKind == MethodKind.LocalFunction || method.DeclaringSyntaxReferences.Length == 0) { return false; }

            for (var type = testClass; type != null; type = type.BaseType)
            {
                if (TestUtils.SymbolEquals(method.ContainingType.OriginalDefinition, type.OriginalDefinition)) { return true; }
            }
            return false;
        }

        private ImmutableArray<IOperation> ReadCalls(IMethodSymbol method)
        {
            var found = ImmutableArray.CreateBuilder<IOperation>();
            // The code of a partial method is in its implementation part
            foreach (var reference in (method.PartialImplementationPart ?? method).DeclaringSyntaxReferences)
            {
                var node = reference.GetSyntax();
                // A base class in another project of the solution has code that this compilation cannot read
                if (!compilation.ContainsSyntaxTree(node.SyntaxTree)) { continue; }

                var body = compilation.GetSemanticModel(node.SyntaxTree).GetOperation(node);
                if (body is null) { continue; }

                found.AddRange(body.DescendantsAndSelf().Where(operation => operation is IInvocationOperation
                    || operation is IMethodReferenceOperation || operation is IDynamicInvocationOperation || operation is IInvalidOperation));
            }
            return found.ToImmutable();
        }
    }
}