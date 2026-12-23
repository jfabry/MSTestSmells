using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TestSmells
{
    /// <summary>
    /// A text key for an operation, such that two operations that mean the same thing have the same key (and the key is cheap to
    /// group by, unlike comparing every pair). What is compared is what the code binds to, not how it is written: a reference is its
    /// symbol, so <c>Foo()</c> and <c>this.Foo()</c> match, and so do <c>Math.Abs(x)</c> and <c>System.Math.Abs(x)</c>, but two locals
    /// with the same name in different scopes do not; an expression with a constant value is that value together with its type
    /// (<c>1 + 2</c> is the int <c>3</c>, but <c>1</c>, <c>1L</c> and <c>1.0</c> are three different keys); and
    /// whitespace, comments and parentheses never matter.
    /// </summary>
    internal sealed class OperationKey
    {
        // A symbol that tells overloads and generic instantiations apart
        private static readonly SymbolDisplayFormat SymbolFormat = new SymbolDisplayFormat(
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
            genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
            memberOptions: SymbolDisplayMemberOptions.IncludeContainingType | SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeExplicitInterface,
            parameterOptions: SymbolDisplayParameterOptions.IncludeType,
            miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

        private readonly Dictionary<ISymbol, string> symbolKeys = new Dictionary<ISymbol, string>(SymbolEqualityComparer.Default);

        /// <summary>The key of an operation (see the class remarks).</summary>
        public string Of(IOperation operation)
        {
            var key = new StringBuilder();
            Append(key, operation);
            return key.ToString();
        }

        /// <summary>The key of a node compared by its source tokens: the same code, whatever the whitespace and comments.</summary>
        public string OfTokens(SyntaxNode node)
        {
            var key = new StringBuilder();
            AppendTokens(key, node);
            return key.ToString();
        }

        /// <summary>The key of a symbol: what it is, for a local or parameter where it is declared.</summary>
        public void AppendSymbol(StringBuilder key, ISymbol symbol)
        {
            switch (symbol)
            {
                case null:
                    key.Append("null");
                    break;
                case ILocalSymbol _:
                case IParameterSymbol _:
                case IRangeVariableSymbol _:
                    // Another local with the same name is another variable: tell them apart by their declaration
                    var location = symbol.Locations.FirstOrDefault(candidate => candidate.IsInSource);
                    key.Append(symbol.Name).Append('@');
                    if (location != null) { key.Append(location.SourceTree.FilePath).Append(':').Append(location.SourceSpan.Start); }
                    else if (symbol is IParameterSymbol parameter) { key.Append('#').Append(parameter.Ordinal); }
                    break;
                default:
                    if (!symbolKeys.TryGetValue(symbol, out var text))
                    {
                        text = symbol.ToDisplayString(SymbolFormat);
                        symbolKeys.Add(symbol, text);
                    }
                    key.Append(text);
                    break;
            }
        }

        private void Append(StringBuilder key, IOperation operation)
        {
            if (operation == null) { key.Append("null"); return; }

            if (operation.ConstantValue.HasValue)
            {
                AppendConstant(key, operation);
                return;
            }

            switch (operation)
            {
                // parentheses: what they group is in the shape of the tree, so they add nothing to the key
                case IParenthesizedOperation parenthesized: Append(key, parenthesized.Operand); return;
                case ILocalReferenceOperation local: key.Append("local("); AppendSymbol(key, local.Local); break;
                case IParameterReferenceOperation parameter: key.Append("parameter("); AppendSymbol(key, parameter.Parameter); break;
                case IFieldReferenceOperation field: key.Append("field("); AppendSymbol(key, field.Field); break;
                case IPropertyReferenceOperation property: key.Append("property("); AppendSymbol(key, property.Property); break;
                // this: written out or implied is the same
                case IInstanceReferenceOperation instance: key.Append("this(").Append(instance.ReferenceKind); break;
                case IInvocationOperation invocation: key.Append("call("); AppendSymbol(key, invocation.TargetMethod); break;
                case IArgumentOperation argument: key.Append("argument(").Append(argument.Parameter?.Name); break;
                case IConversionOperation conversion:
                    key.Append("convert(").Append(conversion.IsTryCast).Append(conversion.IsChecked);
                    AppendSymbol(key, conversion.OperatorMethod);
                    AppendSymbol(key, conversion.Type);
                    break;
                case IBinaryOperation binary: key.Append("binary(").Append(binary.OperatorKind); AppendSymbol(key, binary.OperatorMethod); break;
                case IUnaryOperation unary: key.Append("unary(").Append(unary.OperatorKind); AppendSymbol(key, unary.OperatorMethod); break;
                case IObjectCreationOperation creation: key.Append("new("); AppendSymbol(key, creation.Constructor); break;
                case IArrayCreationOperation array: key.Append("newarray("); AppendSymbol(key, array.Type); break;
                case IArrayInitializerOperation _: key.Append("arrayinit("); break;
                case IArrayElementReferenceOperation _: key.Append("element("); break;
                case IConditionalOperation _: key.Append("conditional("); break;
                case ITypeOfOperation typeOf: key.Append("typeof("); AppendSymbol(key, typeOf.TypeOperand); break;
                case IDefaultValueOperation defaultValue: key.Append("default("); AppendSymbol(key, defaultValue.Type); break;
                default:
                    key.Append("tokens(");
                    AppendTokens(key, operation.Syntax);
                    key.Append(')');
                    return;
            }

            foreach (var child in operation.ChildOperations)
            {
                key.Append(',');
                Append(key, child);
            }
            key.Append(')');
        }

        private void AppendConstant(StringBuilder key, IOperation operation)
        {
            key.Append("const(");
            AppendSymbol(key, operation.Type);
            key.Append(':');
            switch (operation.ConstantValue.Value)
            {
                case null: key.Append("null"); break;
                // The length keeps a text that looks like the rest of a key from being mistaken for it
                case string text: key.Append(text.Length).Append(':').Append(text); break;
                case System.IFormattable number: key.Append(number.ToString(null, CultureInfo.InvariantCulture)); break;
                case var other: key.Append(other); break;
            }
            key.Append(')');
        }

        private static void AppendTokens(StringBuilder key, SyntaxNode node)
        {
            foreach (var token in node.DescendantTokens())
            {
                key.Append(token.Text.Length).Append(':').Append(token.Text);
            }
        }
    }
}