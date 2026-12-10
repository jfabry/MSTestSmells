using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace TestSmells.Compendium.GeneralFixture
{
    public class GeneralFixtureAnalyzer
    {
        public const string DiagnosticId = "GeneralFixture";


        private static readonly LocalizableString Title = new LocalizableResourceString(nameof(Resources.AnalyzerTitle), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString MessageFormat = new LocalizableResourceString(nameof(Resources.AnalyzerMessageFormat), Resources.ResourceManager, typeof(Resources));
        private static readonly LocalizableString Description = new LocalizableResourceString(nameof(Resources.AnalyzerDescription), Resources.ResourceManager, typeof(Resources));
        private const string Category = "Test Smells";

        internal static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(DiagnosticId, Title, MessageFormat, Category, DiagnosticSeverity.Warning, isEnabledByDefault: true, description: Description);


        /// <summary>
        /// Unlike the other smells this one works per test class, not per test method: from the compilation start it registers a
        /// symbol-start action over named types. Does nothing if TestInitializeAttribute cannot be resolved.
        /// </summary>
        internal static void RegisterClassAnalysis(CompilationStartAnalysisContext context, INamedTypeSymbol testClassAttr, INamedTypeSymbol testMethodAttr)
        {
            var initTestMethodAttr = context.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.TestInitializeAttribute");
            if (initTestMethodAttr is null) { return; }

            var analyzeClass = AnalyzeClassSymbol(testClassAttr, initTestMethodAttr, testMethodAttr);

            context.RegisterSymbolStartAction(analyzeClass, SymbolKind.NamedType);
        }

        /// <summary>
        /// Returns the symbol-start action for a class: for a [TestClass] with a [TestInitialize] method it collects the fields
        /// (also those inherited from the base classes), the test methods and the init method, and registers the operation analysis (AnalyzeMethodOperations) and the symbol-end
        /// analysis (AnalyzeSymbolEnd) that reports. Other classes are skipped.
        /// </summary>
        private static Action<SymbolStartAnalysisContext> AnalyzeClassSymbol(INamedTypeSymbol testClassAttr, INamedTypeSymbol initTestMethodAttr, INamedTypeSymbol testMethodAttr)
        {
            return (SymbolStartAnalysisContext context) =>
            {
                var classSymbol = (INamedTypeSymbol)context.Symbol;
                if (!TestUtils.AttributeIsInSymbol(testClassAttr, classSymbol)) { return; }

                IMethodSymbol testInitMethod = null;
                var testMethods = new List<IMethodSymbol>();
                var fields = new List<IFieldSymbol>();
                var members = classSymbol.GetMembers();
                foreach (var member in members)
                {
                    if (member.Kind == SymbolKind.Method)
                    {
                        if (TestUtils.AttributeIsInSymbol(testMethodAttr, member)) { testMethods.Add((IMethodSymbol)member); }
                        if (TestUtils.AttributeIsInSymbol(initTestMethodAttr, member)) { testInitMethod = (IMethodSymbol)member; }

                    }
                    if (member.Kind == SymbolKind.Field)
                    {
                        fields.Add((IFieldSymbol)member);
                    }
                }
                if (testInitMethod == null) return;

                //the init method can assign the fields inherited from the base classes too
                for (var baseType = classSymbol.BaseType; baseType != null; baseType = baseType.BaseType)
                {
                    fields.AddRange(baseType.GetMembers().OfType<IFieldSymbol>());
                }

                var initFields = new ConcurrentBag<Tuple<IFieldSymbol, Location>>();

                var usedFieldsPerTest = new ConcurrentDictionary<IMethodSymbol, List<IFieldSymbol>>(SymbolEqualityComparer.Default);


                var analyzeOperations = AnalyzeMethodOperations(fields, testInitMethod, testMethods, initFields, usedFieldsPerTest);
                context.RegisterOperationAction(analyzeOperations, OperationKind.MethodBody);


                var analyzeSymbolEnd = AnalyzeSymbolEnd(testInitMethod, initFields, usedFieldsPerTest);
                context.RegisterSymbolEndAction(analyzeSymbolEnd);

            };
        }

        /// <summary>
        /// Runs at the end of the class: for each test, reports every assignment in the [TestInitialize] method whose field the
        /// test never references, at that assignment (a field assigned twice is reported twice).
        /// </summary>
        private static Action<SymbolAnalysisContext> AnalyzeSymbolEnd(IMethodSymbol testInitMethod,
            ConcurrentBag<Tuple<IFieldSymbol, Location>> initFields,
            ConcurrentDictionary<IMethodSymbol, List<IFieldSymbol>> usedFieldsPerTest)
        {
            return (SymbolAnalysisContext context) =>
            {
                foreach (var pair in usedFieldsPerTest)
                {
                    var unusedFields = new List<Tuple<IFieldSymbol, Location>>(initFields);
                    var testMethodName = pair.Key.Name;
                    var usedFields = pair.Value;
                    foreach (var usedField in usedFields)
                    {
                        foreach (var fieldTuple in initFields.Where(t => TestUtils.SymbolEquals(t.Item1, usedField)))
                        {
                            unusedFields.Remove(fieldTuple);
                        }
                    }

                    foreach (var (symbol, location) in unusedFields)
                    {


                        var diagnostic = Diagnostic.Create(Rule, location, properties: TestUtils.ImmProperty("MethodName", testInitMethod.ToString()), symbol.Name, testMethodName);
                        context.ReportDiagnostic(diagnostic);
                    }
                    
                }
            };

        }

        /// <summary>
        /// Analyzes method bodies. In the [TestInitialize] method it records the field of every plain assignment (=) to a field
        /// of this class or of one of its base classes (not to a field of an unrelated class), with the location of the assignment; in a test method it records the fields
        /// the test references, keyed by the test method (overloads of a test are separate entries, and are reported separately).
        /// </summary>
        private static Action<OperationAnalysisContext> AnalyzeMethodOperations(List<IFieldSymbol> fields,
            IMethodSymbol testInitMethod,
            List<IMethodSymbol> testMethods,
            ConcurrentBag<Tuple<IFieldSymbol, Location>> initFields,
            ConcurrentDictionary<IMethodSymbol, List<IFieldSymbol>> usedFieldsPerTest
            )
        {
            return (OperationAnalysisContext context) =>
            {
                var method = (IMethodBodyOperation)context.Operation;

                var methodSymbol = context.ContainingSymbol;
                //find all defined fields in the init method
                if (TestUtils.SymbolEquals(methodSymbol, testInitMethod))
                {
                    //find all fields that are assigned in the init method
                    var fieldAssignments = method.Descendants()
                            .Where(o => o.Kind == OperationKind.SimpleAssignment)
                            .Cast<ISimpleAssignmentOperation>()
                            .Where(a => a.Target.Kind == OperationKind.FieldReference);
                    foreach (var assignment in fieldAssignments)
                    {
                        var targetField = (IFieldReferenceOperation)assignment.Target;
                        var fieldSymbol = targetField.Field;
                        //a field of an unrelated class can never be used by the tests as a fixture field
                        if (!fields.Any(f => TestUtils.SymbolEquals(f.OriginalDefinition, fieldSymbol.OriginalDefinition))) { continue; }
                        initFields.Add(new Tuple<IFieldSymbol, Location>(fieldSymbol, assignment.Syntax.GetLocation()));
                    }
                    return;

                }
                //find all fields used in a test method
                else if (testMethods.Any(ms => TestUtils.SymbolEquals(methodSymbol, ms)))
                {
                    var used_fields = new List<IFieldSymbol>();
                    //find all fields that are assigned in the init method
                    var fieldReferences = method.Descendants()
                            .Where(o => o.Kind == OperationKind.FieldReference)
                            .Cast<IFieldReferenceOperation>();
                    foreach (var fieldRef in fieldReferences)
                    {
                        var fieldSymbol = fieldRef.Field;
                        used_fields.Add(fieldSymbol);
                    }
                    usedFieldsPerTest.TryAdd((IMethodSymbol)methodSymbol, used_fields);
                    return;
                }

            };
        }


    }
}
