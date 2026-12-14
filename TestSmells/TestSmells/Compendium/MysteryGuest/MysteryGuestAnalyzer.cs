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
    public class MysteryGuestAnalyzer
    {
        public const string DiagnosticId = "MysteryGuest";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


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
            "OpenRead"
        };

        private static readonly string[] FileMethodsWrite =
        {
            "AppendAllLines",
            "AppendAllLinesAsync",
            "AppendAllText",
            "AppendAllTextAsync",
            "AppendText",
            "Create",
            "CreateText",
            "OpenWrite",
            "WriteAllBytes",
            "WriteAllBytesAsync",
            "WriteAllLines",
            "WriteAllLinesAsync",
            "WriteAllText",
            "WriteAllTextAsync",
        };

        private static readonly string[] FileStreamMethods =
        {
            "BeginRead",
            "EndRead",
            "Read",
            "ReadAsync",
            "ReadByte",
        };

        private static readonly string[] FileStreamMethodsWrite =
        {
            "BeginWrite",
            "EndWrite",
            "Write",
            "WriteAsync",
            "WriteByte",
        };


        /// <summary>
        /// The System.IO symbols the analysis needs, resolved once per compilation: the File and FileStream types and
        /// their read and write methods.
        /// </summary>
        public class FileSymbols
        {
            public readonly IMethodSymbol[] WriteMethods;
            public readonly IMethodSymbol[] ReadMethods;

            public readonly INamedTypeSymbol FileClass;
            public readonly INamedTypeSymbol FileStreamClass;

            public FileSymbols(Compilation compilation)
            {
                var fileClass = compilation.GetTypeByMetadataName("System.IO.File");
                var fileReadMethods = GetMethods(fileClass, FileMethods);

                var fileStreamClass = compilation.GetTypeByMetadataName("System.IO.FileStream");
                var fileStreamReadMethods = GetMethods(fileStreamClass, FileStreamMethods);

                var readMethods = fileReadMethods.Concat(fileStreamReadMethods).ToArray();

                var fileWriteMethods = GetMethods(fileClass, FileMethodsWrite);
                var fileStreamWriteMethods = GetMethods(fileStreamClass, FileStreamMethodsWrite);
                var writeMethods = fileWriteMethods.Concat(fileStreamWriteMethods).ToArray();


                WriteMethods = writeMethods;
                ReadMethods = readMethods;
                FileClass = fileClass;
                FileStreamClass = fileStreamClass;
            }
        }


        /// <summary>
        /// The methods with the given names on the type and on all its base types.
        /// </summary>
        private static IMethodSymbol[] GetMethods(INamedTypeSymbol fileClass, string[] methodNames)
        {
            var methods = new List<IMethodSymbol>();
            while (fileClass != null)
            {
                foreach (var methodName in methodNames)
                {
                    foreach (var method in fileClass.GetMembers(methodName))
                    {
                        methods.Add((IMethodSymbol)method);
                    }
                }
                fileClass = fileClass.BaseType;
            }

            return methods.ToArray();
        }

        /// <summary>
        /// During the analysis of a test method, collects its file read calls, its file write calls and its string literals that
        /// match an ignored file; the verdict is given when the method ends.
        /// </summary>
        internal static void RegisterTwoPartAnalysis(SymbolStartAnalysisContext context, FileSymbols fileSymbols)
        {
            ConcurrentBag<IInvocationOperation> writeBag = new ConcurrentBag<IInvocationOperation>();
            ConcurrentBag<IInvocationOperation> readBag = new ConcurrentBag<IInvocationOperation>();
            ConcurrentBag<ILiteralOperation> ignoredFilesBag = new ConcurrentBag<ILiteralOperation>();
            // The IgnoredFiles setting of the file, read once per test method instead of once per literal
            var ignoredFilesPerFile = new ConcurrentDictionary<SyntaxTree, List<string>>();


            

            context.RegisterOperationAction(AnalyzeLiteralOperations(ignoredFilesBag, ignoredFilesPerFile), OperationKind.Literal);
            context.RegisterOperationAction(AnalyzeInvocationOperations(writeBag, readBag, fileSymbols), OperationKind.Invocation);


            context.RegisterSymbolEndAction(AnalyzeBags(ignoredFilesBag, writeBag, readBag));
        }

        /// <summary>
        /// Runs at the end of the test method: unless the method contains a write call or an ignored file literal,
        /// reports every file read call.
        /// </summary>
        private static Action<SymbolAnalysisContext> AnalyzeBags(ConcurrentBag<ILiteralOperation> ignoredFilesBag, ConcurrentBag<IInvocationOperation> writeBag, ConcurrentBag<IInvocationOperation> readBag)
        {
            return (SymbolAnalysisContext context) =>
            {
                if (writeBag.Count > 0 || ignoredFilesBag.Count > 0) { return; }
                foreach (var readOperation in readBag)
                {
                    var diagnostic = Diagnostic.Create(Rule, readOperation.Syntax.GetLocation(), properties: TestUtils.MethodNameProperty(context), context.Symbol.Name, readOperation.TargetMethod.Name);
                    context.ReportDiagnostic(diagnostic);
                }
            };
        }

        /// <summary>
        /// Collects the string literals in the test method that contain one of the IgnoredFiles entries of the options. Only
        /// literals written in the method count: a field or class-level constant that it references does not, while the literal in
        /// a local variable's initializer does.
        /// </summary>
        private static Action<OperationAnalysisContext> AnalyzeLiteralOperations(ConcurrentBag<ILiteralOperation> ignoredFilesBag, ConcurrentDictionary<SyntaxTree, List<string>> ignoredFilesPerFile)
        {
            return (OperationAnalysisContext context) =>
            {
                var literal = (ILiteralOperation)context.Operation;

                if (literal.Type?.SpecialType == SpecialType.System_String && literal.ConstantValue.HasValue)
                {
                    // Only string literals need the setting (most literals are numbers)
                    List<string> ignoredFilesList = TestUtils.GetOptionsOfFile(context, ignoredFilesPerFile, GetIgnoredFilesFromOptions);
                    if (ignoredFilesList.Any(f => literal.ConstantValue.Value.ToString().Contains(f)))
                    {
                        ignoredFilesBag.Add(literal);
                    }
                }
            };
        }

        /// <summary>
        /// Sorts invocations into the read and write bags by target method. The method lists also hold the methods of the base
        /// types (Stream, ...), so a call on an instance only counts if the type of the instance is FileStream or a subclass of it
        /// (a call through a Stream variable does not count); static calls are matched by method alone. A method that a subclass
        /// overrides is matched through the method it overrides.
        /// </summary>
        private static Action<OperationAnalysisContext> AnalyzeInvocationOperations(ConcurrentBag<IInvocationOperation> writeBag, ConcurrentBag<IInvocationOperation> readBag, FileSymbols fileSymbols)
        {
            return (OperationAnalysisContext context) =>
            {
                IMethodSymbol[] readMethods = fileSymbols.ReadMethods;
                IMethodSymbol[] writeMethods = fileSymbols.WriteMethods;
                INamedTypeSymbol fileClass = fileSymbols.FileClass;
                INamedTypeSymbol fileStreamClass = fileSymbols.FileStreamClass;

                var invocation = (IInvocationOperation)context.Operation;

                //Check if the method are called from the file classes instead of any parent class
                //FileStream.ReadAsync and Stream.ReadAsync are the smae symbol,
                //but if ReadAsync is called from a FileStream object, it is a file read method
                var methodIsStatic = invocation.Instance is null;
                if (!methodIsStatic)
                {
                    var methodInstanceIsFile = DerivesFromOrIs(invocation.Instance.Type, fileClass);
                    var methodInstanceIsFileStream = DerivesFromOrIs(invocation.Instance.Type, fileStreamClass);
                    if (!(methodInstanceIsFile || methodInstanceIsFileStream)) { return; }
                }

                //the called method, then the methods it overrides
                var targets = new List<IMethodSymbol>();
                for (var target = invocation.TargetMethod.OriginalDefinition; target != null; target = target.OverriddenMethod?.OriginalDefinition)
                {
                    targets.Add(target);
                }

                if (targets.Any(t => TestUtils.MethodIsInList(t, readMethods)))
                {
                    readBag.Add(invocation);
                }
                if (targets.Any(t => TestUtils.MethodIsInList(t, writeMethods)))
                {
                    writeBag.Add(invocation);
                }
            };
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
