using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace TestSmells.Compendium.MysteryGuest
{
    /// <summary>
    /// Mystery Guest: a test, or the setup of its class, that uses a file or a folder from outside the code. Only what is done with
    /// the methods and constructors of File, Directory, FileInfo, DirectoryInfo, FileStream, StreamReader and StreamWriter is seen.
    /// Databases, web calls, files loaded in another way (XDocument.Load, ZipFile.OpenRead) and the properties of FileInfo
    /// (Exists, Length) are not detected, and checking that something exists (File.Exists, Directory.Exists) is not reported.
    /// </summary>
    public class MysteryGuestAnalyzer
    {
        public const string DiagnosticId = "MysteryGuest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        // What a method or a constructor does to a file or a folder. Read: it opens or reads one by its path, or lists it (only checking
        // that it exists is not a read). StreamRead: it reads from a FileStream, which is a file that was opened somewhere. Write: it
        // creates or changes one.
        internal enum Use { None, Read, StreamRead, Write }

        // The methods by name. Open: the ones that read or write depending on their FileMode argument.
        private static readonly string[] FileMethods =
        {
            "ReadAllBytes",
            "ReadAllBytesAsync",
            "ReadAllLines",
            "ReadAllLinesAsync",
            "ReadAllText",
            "ReadAllTextAsync",
            "ReadLines",
            "ReadLinesAsync",
            "OpenRead",
            "OpenText"
        };

        private static readonly string[] FileMethodsOpen = { "Open", "OpenHandle" };

        private static readonly string[] FileMethodsWrite =
        {
            "AppendAllLines",
            "AppendAllLinesAsync",
            "AppendAllText",
            "AppendAllTextAsync",
            "AppendText",
            "Copy",
            "Create",
            "CreateText",
            "Move",
            "OpenWrite",
            "Replace",
            "WriteAllBytes",
            "WriteAllBytesAsync",
            "WriteAllLines",
            "WriteAllLinesAsync",
            "WriteAllText",
            "WriteAllTextAsync",
        };

        private static readonly string[] DirectoryMethods =
        {
            "EnumerateDirectories",
            "EnumerateFiles",
            "EnumerateFileSystemEntries",
            "GetDirectories",
            "GetFiles",
            "GetFileSystemEntries",
        };

        private static readonly string[] DirectoryMethodsWrite = { "CreateDirectory", "Move" };

        private static readonly string[] FileStreamMethods =
        {
            "BeginRead",
            "EndRead",
            "Read",
            "ReadAsync",
            "ReadByte",
            "ReadExactly",
            "ReadExactlyAsync",
        };

        private static readonly string[] FileStreamMethodsWrite =
        {
            "BeginWrite",
            "EndWrite",
            "Write",
            "WriteAsync",
            "WriteByte",
        };

        private static readonly string[] FileInfoMethods = { "OpenRead", "OpenText" };

        private static readonly string[] FileInfoMethodsOpen = { "Open" };

        private static readonly string[] FileInfoMethodsWrite = { "AppendText", "CopyTo", "Create", "CreateText", "MoveTo", "OpenWrite", "Replace" };

        private static readonly string[] DirectoryInfoMethods =
        {
            "EnumerateDirectories",
            "EnumerateFiles",
            "EnumerateFileSystemInfos",
            "GetDirectories",
            "GetFiles",
            "GetFileSystemInfos",
        };

        private static readonly string[] DirectoryInfoMethodsWrite = { "Create", "CreateSubdirectory", "MoveTo" };


        /// <summary>
        /// The System.IO symbols the analysis needs, resolved once per compilation: the types of the files and folders with their read
        /// and write methods, and the exceptions that say that a file is not there.
        /// </summary>
        public class FileSymbols
        {
            /// <summary>
            /// A type with its methods that read, write, or do either according to the FileMode they are given.
            /// </summary>
            internal sealed class Owner
            {
                public readonly INamedTypeSymbol Type;
                public readonly HashSet<IMethodSymbol> Read;
                public readonly HashSet<IMethodSymbol> Open;
                public readonly HashSet<IMethodSymbol> Write;
                public readonly bool ReadsAreStreamReads;

                public Owner(INamedTypeSymbol type, string[] read, string[] open, string[] write, bool readsAreStreamReads = false)
                {
                    Type = type;
                    Read = GetMethods(type, read);
                    Open = GetMethods(type, open);
                    Write = GetMethods(type, write);
                    ReadsAreStreamReads = readsAreStreamReads;
                }
            }

            // File and Directory have static methods, the others are called on an instance
            private readonly Owner[] staticOwners;
            private readonly Owner[] instanceOwners;
            private readonly HashSet<string> methodNames;

            private readonly INamedTypeSymbol fileStreamClass;
            private readonly INamedTypeSymbol streamReaderClass;
            private readonly INamedTypeSymbol streamWriterClass;

            private readonly HashSet<IMethodSymbol> throwsExceptionAssertions;
            private readonly INamedTypeSymbol[] notFoundExceptions;

            public FileSymbols(Compilation compilation)
            {
                INamedTypeSymbol Type(string name) => compilation.GetTypeByMetadataName("System.IO." + name);

                fileStreamClass = Type("FileStream");
                streamReaderClass = Type("StreamReader");
                streamWriterClass = Type("StreamWriter");

                staticOwners = new[]
                {
                    new Owner(Type("File"), FileMethods, FileMethodsOpen, FileMethodsWrite),
                    new Owner(Type("Directory"), DirectoryMethods, new string[0], DirectoryMethodsWrite),
                }.Where(owner => owner.Type != null).ToArray();
                instanceOwners = new[]
                {
                    new Owner(fileStreamClass, FileStreamMethods, new string[0], FileStreamMethodsWrite, readsAreStreamReads: true),
                    new Owner(Type("FileInfo"), FileInfoMethods, FileInfoMethodsOpen, FileInfoMethodsWrite),
                    new Owner(Type("DirectoryInfo"), DirectoryInfoMethods, new string[0], DirectoryInfoMethodsWrite),
                }.Where(owner => owner.Type != null).ToArray();

                methodNames = new HashSet<string>(
                    new[] { FileMethods, FileMethodsOpen, FileMethodsWrite, DirectoryMethods, DirectoryMethodsWrite, FileStreamMethods, FileStreamMethodsWrite,
                        FileInfoMethods, FileInfoMethodsOpen, FileInfoMethodsWrite, DirectoryInfoMethods, DirectoryInfoMethodsWrite }.SelectMany(names => names));

                throwsExceptionAssertions = TestUtils.GetAssertionMethodSymbols(compilation, new[] { "ThrowsException", "ThrowsExceptionAsync" });
                notFoundExceptions = new[] { Type("FileNotFoundException"), Type("DirectoryNotFoundException") }.Where(type => type != null).ToArray();
            }

            /// <summary>
            /// What a call does to a file or a folder. The method lists also hold the methods of the base types (Stream, ...), so a call
            /// on an instance only counts if the type of the instance is the type of the list or a subclass of it (a call through a
            /// Stream variable does not count); static calls are matched by method alone. A method that a subclass overrides is matched
            /// through the method it overrides.
            /// </summary>
            internal Use Classify(IInvocationOperation invocation)
            {
                if (!methodNames.Contains(invocation.TargetMethod.Name)) { return Use.None; }

                var instance = invocation.Instance;
                var owners = instance is null ? staticOwners : instanceOwners;

                //the called method, then the methods it overrides
                var targets = new List<IMethodSymbol>();
                for (var target = invocation.TargetMethod.OriginalDefinition; target != null; target = target.OverriddenMethod?.OriginalDefinition)
                {
                    targets.Add(target);
                }

                foreach (var owner in owners)
                {
                    if (instance != null && !DerivesFromOrIs(instance.Type, owner.Type)) { continue; }

                    if (targets.Any(t => TestUtils.MethodIsInList(t, owner.Write))) { return Use.Write; }
                    if (targets.Any(t => TestUtils.MethodIsInList(t, owner.Open))) { return OpensExistingFile(invocation.Arguments) ? Use.Read : Use.Write; }
                    if (targets.Any(t => TestUtils.MethodIsInList(t, owner.Read))) { return owner.ReadsAreStreamReads ? Use.StreamRead : Use.Read; }
                }
                return Use.None;
            }

            /// <summary>
            /// What making an object does to a file: a StreamReader, a StreamWriter or a FileStream (exactly these types, a subclass does
            /// its own thing) made from a path. A FileStream reads or writes according to its FileMode.
            /// </summary>
            internal Use Classify(IObjectCreationOperation creation)
            {
                var constructor = creation.Constructor;
                if (constructor is null || !constructor.Parameters.Any(p => p.Name == "path" && p.Type.SpecialType == SpecialType.System_String)) { return Use.None; }

                var type = constructor.ContainingType.OriginalDefinition;
                if (TestUtils.SymbolEquals(type, streamReaderClass)) { return Use.Read; }
                if (TestUtils.SymbolEquals(type, streamWriterClass)) { return Use.Write; }
                if (TestUtils.SymbolEquals(type, fileStreamClass)) { return OpensExistingFile(creation.Arguments) ? Use.Read : Use.Write; }
                return Use.None;
            }

            /// <summary>
            /// True if the operation is in the action of <c>Assert.ThrowsException</c> for a FileNotFoundException or a
            /// DirectoryNotFoundException (or a subclass): the test expects the file not to be there, it does not depend on its contents.
            /// </summary>
            internal bool ExpectsMissingFile(IOperation operation)
            {
                if (throwsExceptionAssertions.Count == 0 || notFoundExceptions.Length == 0) { return false; }

                return TestUtils.EnclosingActionInvocations(operation, throwsExceptionAssertions)
                    .Any(invocation => invocation.TargetMethod.TypeArguments.Any(type => notFoundExceptions.Any(notFound => DerivesFromOrIs(type, notFound))));
            }
        }


        /// <summary>
        /// The methods with the given names on the type and on all its base types.
        /// </summary>
        private static HashSet<IMethodSymbol> GetMethods(INamedTypeSymbol type, string[] methodNames)
        {
            var methods = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            for (; type != null; type = type.BaseType)
            {
                foreach (var methodName in methodNames)
                {
                    foreach (var method in type.GetMembers(methodName).OfType<IMethodSymbol>())
                    {
                        methods.Add(method);
                    }
                }
            }

            return methods;
        }

        /// <summary>
        /// False when the FileMode argument says that the file is created or changed (CreateNew, Create, OpenOrCreate, Truncate,
        /// Append): opening it then is a write. True for FileMode.Open, and when there is no mode, or it is not a constant, because
        /// the file is then taken to exist.
        /// </summary>
        private static bool OpensExistingFile(ImmutableArray<IArgumentOperation> arguments)
        {
            const int fileModeOpen = 3;
            var mode = arguments.FirstOrDefault(argument => argument.Parameter?.Name == "mode");
            if (mode is null || !mode.Value.ConstantValue.HasValue) { return true; }
            return Convert.ToInt64(mode.Value.ConstantValue.Value) == fileModeOpen;
        }

        /// <summary>
        /// Registers the analysis of a method that is analyzed for this smell: a test method, or a setup method of a test class.
        /// </summary>
        internal static void RegisterAnalysis(SymbolStartAnalysisContext context, FileSymbols fileSymbols)
        {
            context.RegisterOperationBlockAction(AnalyzeMethod(fileSymbols));
        }

        /// <summary>
        /// Looks at the whole method once. It reports each call or object creation that opens or reads a file or a folder, by its
        /// path, also the copy or move that takes its contents from one. In a method that writes files itself (see
        /// FileSymbols.Classify), only the reads of a path that is written out in the method (see WrittenOutPaths) and that the
        /// method does not write are reported: the others may be reads of the files that it makes. Left out in any method: a read
        /// on a stream that the method opened (it is reported where it was opened, once), a read that expects the file to be
        /// missing, and a read of a file from the IgnoredFiles setting.
        /// </summary>
        private static Action<OperationBlockAnalysisContext> AnalyzeMethod(FileSymbols fileSymbols)
        {
            return (OperationBlockAnalysisContext context) =>
            {
                var reads = new List<IOperation>();
                var streamReads = new List<IInvocationOperation>();
                var writes = new List<IOperation>();
                var openedStreams = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
                var assignedValues = new Dictionary<ILocalSymbol, List<IOperation>>(SymbolEqualityComparer.Default);
                // Locals that are also added to (+=): what they are given is not what they hold
                var addedTo = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);

                void Sort(Use use, IOperation operation)
                {
                    switch (use)
                    {
                        case Use.Write:
                            writes.Add(operation);
                            break;
                        case Use.Read:
                            reads.Add(operation);
                            var local = OpenedInto(operation);
                            if (local != null) { openedStreams.Add(local); }
                            break;
                        case Use.StreamRead:
                            streamReads.Add((IInvocationOperation)operation);
                            break;
                    }
                }

                foreach (var block in context.OperationBlocks)
                {
                    foreach (var operation in block.DescendantsAndSelf())
                    {
                        switch (operation)
                        {
                            case IVariableDeclaratorOperation { Initializer: { } initializer } declarator:
                                AddAssignedValue(assignedValues, declarator.Symbol, initializer.Value);
                                break;
                            case ISimpleAssignmentOperation { Target: ILocalReferenceOperation simpleTarget } assignment:
                                AddAssignedValue(assignedValues, simpleTarget.Local, assignment.Value);
                                break;
                            case ICompoundAssignmentOperation { Target: ILocalReferenceOperation compoundTarget } compound:
                                AddAssignedValue(assignedValues, compoundTarget.Local, compound.Value);
                                addedTo.Add(compoundTarget.Local);
                                break;
                            case IInvocationOperation invocation:
                                Sort(fileSymbols.Classify(invocation), invocation);
                                break;
                            case IObjectCreationOperation creation:
                                Sort(fileSymbols.Classify(creation), creation);
                                break;
                        }
                    }
                }

                // What reads: the reads, and the copies and moves, which read what they copy or move
                var candidates = reads.Concat(writes.Where(IsCopy)).Concat(streamReads.Where(call => !IsOnOpenedStream(call, openedStreams, fileSymbols)));
                if (writes.Count > 0)
                {
                    // Only a path that is written out, and that the method does not write, is certainly a file from outside
                    var paths = new WrittenOutPaths(assignedValues, addedTo);
                    var written = new HashSet<string>(writes.SelectMany(TargetPaths).SelectMany(paths.Of).Select(Normalize), StringComparer.OrdinalIgnoreCase);
                    candidates = candidates.Where(read =>
                    {
                        var sources = paths.Of(SourcePath(read));
                        return sources.Count > 0 && !sources.Any(source => written.Contains(Normalize(source)));
                    });
                }
                // The IgnoredFiles setting of the file, read once per method and only when there is something to report
                var ignoredFilesPerFile = new ConcurrentDictionary<SyntaxTree, List<string>>();
                foreach (var read in candidates)
                {
                    if (fileSymbols.ExpectsMissingFile(read)) { continue; }

                    var ignoredFiles = TestUtils.GetOptionsOfFile(context.Options, read.Syntax.SyntaxTree, ignoredFilesPerFile, GetIgnoredFilesFromOptions);
                    if (ignoredFiles.Count > 0 && PathIsIgnored(read, ignoredFiles, assignedValues)) { continue; }

                    var member = read is IInvocationOperation invocation ? invocation.TargetMethod.Name : ((IObjectCreationOperation)read).Constructor.ContainingType.Name;
                    // The message format uses only {0}: {1}, the method or type that reads, is not shown (the tests leave it out)
                    var diagnostic = Diagnostic.Create(Rule, read.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), context.OwningSymbol.Name, member);
                    context.ReportDiagnostic(diagnostic);
                }
            };
        }

        private static void AddAssignedValue(Dictionary<ILocalSymbol, List<IOperation>> assignedValues, ILocalSymbol local, IOperation value)
        {
            if (!assignedValues.TryGetValue(local, out var values))
            {
                values = new List<IOperation>();
                assignedValues.Add(local, values);
            }
            values.Add(value);
        }

        /// <summary>
        /// The local variable that the result of the operation is put in, at its declaration or by an assignment, if it is (through
        /// casts and parentheses); otherwise null.
        /// </summary>
        private static ILocalSymbol OpenedInto(IOperation opening)
        {
            var current = opening;
            while (current.Parent is IConversionOperation || current.Parent is IParenthesizedOperation) { current = current.Parent; }

            switch (current.Parent)
            {
                case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                    return declarator.Symbol;
                case ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment when assignment.Value == current:
                    return target.Local;
                default:
                    return null;
            }
        }

        /// <summary>
        /// True if the call is made on a stream that the method opened: on the variable that the opening was put in, or on the opening
        /// itself (<c>File.OpenRead(path).Read(...)</c>). The opening is reported already.
        /// </summary>
        private static bool IsOnOpenedStream(IInvocationOperation call, HashSet<ILocalSymbol> openedStreams, FileSymbols fileSymbols)
        {
            var instance = call.Instance;
            while (instance is IConversionOperation || instance is IParenthesizedOperation)
            {
                instance = instance is IConversionOperation conversion ? conversion.Operand : ((IParenthesizedOperation)instance).Operand;
            }

            switch (instance)
            {
                case ILocalReferenceOperation local: return openedStreams.Contains(local.Local);
                case IInvocationOperation invocation: return fileSymbols.Classify(invocation) == Use.Read;
                case IObjectCreationOperation creation: return fileSymbols.Classify(creation) == Use.Read;
                default: return false;
            }
        }

        /// <summary>
        /// True if a string literal in the arguments of the read, or in the instance it is called on, contains one of the ignored files
        /// (without regard to case). The path is often in a variable: the values given to a variable, at its declaration and by
        /// assignments, are searched too, and the variables in them in turn. Only literals count, not a constant that the method
        /// refers to; literals elsewhere in the method (an assertion, an attribute) say nothing about this read. Of a copy or a
        /// move, only the source is searched: that is what is read.
        /// </summary>
        private static bool PathIsIgnored(IOperation read, List<string> ignoredFiles, Dictionary<ILocalSymbol, List<IOperation>> assignedValues)
        {
            var visited = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<IOperation>();

            if (IsCopy(read))
            {
                pending.Push(SourcePath(read));
            }
            else
            {
                if (read is IInvocationOperation invocation && invocation.Instance != null) { pending.Push(invocation.Instance); }
                foreach (var argument in Arguments(read)) { pending.Push(argument.Value); }
            }

            while (pending.Count > 0)
            {
                foreach (var operation in pending.Pop().DescendantsAndSelf())
                {
                    if (operation is ILiteralOperation literal && literal.ConstantValue.Value is string text
                        && ignoredFiles.Any(file => text.IndexOf(file, StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        return true;
                    }

                    if (operation is ILocalReferenceOperation local && visited.Add(local.Local) && assignedValues.TryGetValue(local.Local, out var values))
                    {
                        foreach (var value in values) { pending.Push(value); }
                    }
                }
            }
            return false;
        }

        // The parameters for the file or folder that a copy, a move or a replacement makes
        private static readonly string[] DestinationParameters = { "destFileName", "destinationFileName", "destinationBackupFileName", "destDirName" };

        private static ImmutableArray<IArgumentOperation> Arguments(IOperation callOrCreation)
        {
            return callOrCreation is IInvocationOperation call ? call.Arguments : ((IObjectCreationOperation)callOrCreation).Arguments;
        }

        private static IOperation Argument(IOperation callOrCreation, params string[] parameterNames)
        {
            return Arguments(callOrCreation).FirstOrDefault(argument => parameterNames.Contains(argument.Parameter?.Name))?.Value;
        }

        /// <summary>True for a copy, a move or a replacement: a write that also reads the file it takes the contents from.</summary>
        private static bool IsCopy(IOperation callOrCreation)
        {
            return Argument(callOrCreation, DestinationParameters) != null;
        }

        /// <summary>
        /// The expression that says what a read or a copy reads: the source of a copy or a move, otherwise the path argument. When
        /// there is no such argument, the instance that the call is made on (a FileInfo, a DirectoryInfo or a stream).
        /// </summary>
        private static IOperation SourcePath(IOperation read)
        {
            var path = IsCopy(read) ? Argument(read, "sourceFileName", "sourceDirName") : Argument(read, "path");
            return path ?? (read as IInvocationOperation)?.Instance;
        }

        /// <summary>
        /// The expressions that say what a write writes: the destinations of a copy or a move, otherwise the path argument and the
        /// instance that the call is made on.
        /// </summary>
        private static IEnumerable<IOperation> TargetPaths(IOperation write)
        {
            if (IsCopy(write)) { return Arguments(write).Where(argument => DestinationParameters.Contains(argument.Parameter?.Name)).Select(argument => argument.Value); }

            return new[] { Argument(write, "path"), (write as IInvocationOperation)?.Instance }.Where(path => path != null);
        }

        /// <summary>A path as it is compared: with one kind of slash, and none at the end.</summary>
        private static string Normalize(string path)
        {
            return path.Replace('\\', '/').TrimEnd('/');
        }

        /// <summary>
        /// The paths that an expression can stand for when they are written out in the method: a constant string; a local variable
        /// that is only given such values; strings put together with +, interpolation, Path.Combine or Path.Join from these; also
        /// the path that a FileInfo, a DirectoryInfo or a stream is made from. There are none for a path that is computed, such as
        /// Path.GetTempFileName(), a parameter or a field.
        /// </summary>
        private sealed class WrittenOutPaths
        {
            private static readonly string[] Computed = new string[0];

            private readonly Dictionary<ILocalSymbol, List<IOperation>> assignedValues;
            private readonly HashSet<ILocalSymbol> addedTo;
            // The locals that are being looked up, so that path = Path.Combine(path, "a") does not go round in circles
            private readonly HashSet<ILocalSymbol> pending = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);

            public WrittenOutPaths(Dictionary<ILocalSymbol, List<IOperation>> assignedValues, HashSet<ILocalSymbol> addedTo)
            {
                this.assignedValues = assignedValues;
                this.addedTo = addedTo;
            }

            public IReadOnlyList<string> Of(IOperation expression)
            {
                if (expression is null) { return Computed; }
                if (expression.ConstantValue.HasValue) { return expression.ConstantValue.Value is string text ? new[] { text } : Computed; }

                switch (expression)
                {
                    case IConversionOperation conversion:
                        return Of(conversion.Operand);
                    case IParenthesizedOperation parenthesized:
                        return Of(parenthesized.Operand);
                    case IConditionalOperation conditional:
                        return OfAny(new[] { conditional.WhenTrue, conditional.WhenFalse });
                    case ICoalesceOperation coalesce:
                        return OfAny(new[] { coalesce.Value, coalesce.WhenNull });
                    case ILocalReferenceOperation local:
                        return OfLocal(local.Local);
                    case IBinaryOperation binary when binary.OperatorKind == BinaryOperatorKind.Add:
                        return Together(new[] { binary.LeftOperand, binary.RightOperand }, (start, end) => start + end);
                    case IInterpolatedStringOperation interpolated:
                        var parts = interpolated.Parts.Select(part => part is IInterpolationOperation hole
                            ? (hole.FormatString is null && hole.Alignment is null ? hole.Expression : null)
                            : ((IInterpolatedStringTextOperation)part).Text);
                        return Together(parts, (start, end) => start + end);
                    case IInvocationOperation call when IsPathJoin(call.TargetMethod):
                        return Together(call.Arguments.SelectMany(argument => Elements(argument.Value)), Join);
                    case IObjectCreationOperation creation:
                        return Of(Argument(creation, "path", "fileName"));
                    case IInvocationOperation call when IsFileObject(call.Type):
                        return Of(Argument(call, "path") ?? call.Instance);
                    default:
                        return Computed;
                }
            }

            private IReadOnlyList<string> OfLocal(ILocalSymbol local)
            {
                if (addedTo.Contains(local) || !assignedValues.TryGetValue(local, out var values) || !pending.Add(local)) { return Computed; }

                var paths = OfAny(values);
                pending.Remove(local);
                return paths;
            }

            // Any one of the values: computed as soon as one of them is
            private IReadOnlyList<string> OfAny(IEnumerable<IOperation> values)
            {
                var paths = new List<string>();
                foreach (var value in values)
                {
                    var found = Of(value);
                    if (found.Count == 0) { return Computed; }
                    paths.AddRange(found);
                }
                return paths;
            }

            // The values one after the other: computed as soon as one of them is
            private IReadOnlyList<string> Together(IEnumerable<IOperation> parts, Func<string, string, string> join)
            {
                var paths = new List<string> { "" };
                foreach (var part in parts)
                {
                    var found = Of(part);
                    if (found.Count == 0) { return Computed; }
                    paths = paths.SelectMany(start => found.Select(end => join(start, end))).ToList();
                }
                return paths;
            }

            private static bool IsPathJoin(IMethodSymbol method)
            {
                return (method.Name == "Combine" || method.Name == "Join") && method.ContainingType.ToDisplayString() == "System.IO.Path";
            }

            // Combine and Join take many parts as one params array or collection
            private static IEnumerable<IOperation> Elements(IOperation argument)
            {
                switch (argument)
                {
                    case IArrayCreationOperation array when array.Initializer != null: return array.Initializer.ElementValues;
                    case ICollectionExpressionOperation collection: return collection.Elements;
                    default: return new[] { argument };
                }
            }

            // As Path.Combine does it: a part that starts at a root or a drive replaces what came before
            private static string Join(string start, string end)
            {
                if (start.Length == 0 || end.StartsWith("/") || end.StartsWith("\\") || end.IndexOf(':') == 1) { return end; }
                return start.EndsWith("/") || start.EndsWith("\\") ? start + end : start + "/" + end;
            }

            // What File, FileInfo and Directory give back for a path
            private static bool IsFileObject(ITypeSymbol type)
            {
                return (type?.Name == "FileStream" || type?.Name == "StreamReader" || type?.Name == "StreamWriter" || type?.Name == "DirectoryInfo")
                    && type.ContainingNamespace?.ToDisplayString() == "System.IO";
            }
        }

        private static bool DerivesFromOrIs(ITypeSymbol type, INamedTypeSymbol baseType)
        {
            for (; type != null; type = type.BaseType)
            {
                if (TestUtils.SymbolEquals(type, baseType)) { return true; }
            }
            return false;
        }

        /// <summary>
        /// The entries of the comma separated IgnoredFiles setting (CLI config or .editorconfig), trimmed; an empty list if it is
        /// not set. Empty entries (a blank value or a trailing comma) are skipped: the empty string is contained in every string
        /// literal, so it would make every literal an ignored file.
        /// </summary>
        private static List<string> GetIgnoredFilesFromOptions(AnalyzerConfigOptions fileOptions)
        {
            var ignoredFiles = SettingSingleton.GetSettings(fileOptions, "dotnet_diagnostic.MysteryGuest.IgnoredFiles");


            var ignoredFilesList = new List<string>();
            if (ignoredFiles != null)
            {
                foreach (var filename in ignoredFiles.Split(','))
                {
                    var trimmed = filename.Trim();
                    if (trimmed.Length > 0) { ignoredFilesList.Add(trimmed); }
                }
            }

            return ignoredFilesList;
        }


    }
}