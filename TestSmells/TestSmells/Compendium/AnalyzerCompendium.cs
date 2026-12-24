using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System;
using Microsoft.CodeAnalysis.Operations;
using System.Linq;
using System.Collections.Generic;

using TestSmells.Compendium.ConditionalTest;
using TestSmells.Compendium.EmptyTest;
using TestSmells.Compendium.ExceptionHandling;
using TestSmells.Compendium.MagicNumber;
using TestSmells.Compendium.IgnoredTest;
using TestSmells.Compendium.AssertionRoulette;
using TestSmells.Compendium.RedundantAssertion;
using TestSmells.Compendium.SleepyTest;
using TestSmells.Compendium.MysteryGuest;
using TestSmells.Compendium.DuplicateAssert;
using TestSmells.Compendium.UnknownTest;
using TestSmells.Compendium.EagerTest;
using TestSmells.Compendium.ObviousFail;
using TestSmells.Compendium.GeneralFixture;

namespace TestSmells.Compendium
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]

    public class AnalyzerCompendium : DiagnosticAnalyzer
    {
        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get { return ListOfDiagnostics(); } }

        /// <summary>
        /// The rule of every smell. A rule missing here can never be reported, so add each new smell to this list.
        /// </summary>
        private ImmutableArray<DiagnosticDescriptor> ListOfDiagnostics()
        {
            DiagnosticDescriptor[] Rules =
            {
                EmptyTestAnalyzer.Rule,
                ExceptionHandlingAnalyzer.Rule,
                ConditionalTestAnalyzer.Rule,
                MagicNumberAnalyzer.Rule,
                IgnoredTestAnalyzer.Rule,
                RedundantAssertionAnalyzer.Rule,
                AssertionRouletteAnalyzer.Rule,
                SleepyTestAnalyzer.Rule,
                MysteryGuestAnalyzer.Rule,
                DuplicateAssertAnalyzer.Rule,
                UnknownTestAnalyzer.Rule,
                EagerTestAnalyzer.Rule,
                ObviousFailAnalyzer.Rule,
                GeneralFixtureAnalyzer.Rule,
            };
            return ImmutableArray.Create(Rules);
        }

        /// <summary>
        /// Entry point: skips generated code, allows concurrent analysis and defers the real work to CompilationAction.
        /// </summary>
        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            context.RegisterCompilationStartAction(CompilationAction);
        }
        /// <summary>
        /// Runs once per compilation: looks up the MSTest and System symbols the smells need and registers the smells.
        /// GeneralFixture, which works per test class, is registered as soon as the TestClass and TestMethod attributes are found, and
        /// so are the other smells, except that IgnoredTest needs the Ignore attribute and SleepyTest Thread.Sleep or Task.Delay: a smell
        /// whose symbols are missing is left out on its own. Most of them hang off one symbol-start
        /// action on methods that keeps the test methods (and, for MysteryGuest only, the setup methods; <see cref="TestMethodFinder"/>:
        /// the [TestMethod]s of [TestClass]es, also when they are declared in a base class); IgnoredTest registers two plain symbol
        /// actions, one for methods and one for types. Nothing is registered when the project does not
        /// reference MSTest.
        /// </summary>
        private static void CompilationAction(CompilationStartAnalysisContext compilationContext)
        {

            // Get the attribute symbols from the compilation
            var testClassAttr = compilationContext.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.TestClassAttribute");
            if (testClassAttr is null) { return; }
            var testMethodAttr = compilationContext.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.TestMethodAttribute");
            if (testMethodAttr is null) { return; }

            // Decides which methods are test methods, for the per-method smells and for IgnoredTest
            var testMethods = new TestMethodFinder(compilationContext.Compilation, testClassAttr, testMethodAttr);

            // General Fixture works per test class, not per test method, so it has its own registration.
            GeneralFixtureAnalyzer.RegisterClassAnalysis(compilationContext, testClassAttr, testMethodAttr);

            // Ignored Test needs the Ignore attribute and Sleepy Test needs Thread.Sleep or Task.Delay. A smell whose symbols are missing
            // is left out on its own, the others do not depend on it.
            var ignoreAttr = compilationContext.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.IgnoreAttribute");
            var sleepyTestWaits = SleepyTestAnalyzer.RelevantMethods(compilationContext.Compilation);
            // What the helper methods of the test classes do, shared by the tests that use them
            var sleepyTestFacts = new ConcurrentDictionary<IMethodSymbol, SleepyTestAnalyzer.MethodFacts>(SymbolEqualityComparer.Default);

            // Unknown Test does not report a test with [ExpectedException] (or a subclass of its base attribute): the attribute is the assertion.
            // MSTest 3.1.1 has it; a compilation without it simply has no such tests.
            var expectedExceptionBase = compilationContext.Compilation.GetTypeByMetadataName("Microsoft.VisualStudio.TestTools.UnitTesting.ExpectedExceptionBaseAttribute");

            var allAssertionMethods = TestUtils.GetAssertionMethodSymbols(compilationContext.Compilation);
            var magicNumberAssertions = MagicNumberAnalyzer.RelevantAssertions(compilationContext.Compilation);
            var redundantAssertionAssertions = RedundantAssertionAnalyzer.RelevantAssertions(compilationContext.Compilation);
            var obviousFailAssertions = ObviousFailAnalyzer.RelevantAssertions(compilationContext.Compilation);
            var fileSymbols = new MysteryGuestAnalyzer.FileSymbols(compilationContext.Compilation);
            var exceptionSymbols = new ExceptionHandlingAnalyzer.Symbols(compilationContext.Compilation);


            // We register a Symbol Start Action on every method (SymbolKind.Method): it keeps the test methods, which go to the smells, and
            // the setup methods of a test class, which go to MysteryGuest only
            compilationContext.RegisterSymbolStartAction((symbolStartContext) =>
            {
                var method = (IMethodSymbol)symbolStartContext.Symbol;
                if (!testMethods.IsTestMethod(method))
                {
                    // The setup of a test class is not a test, but a file that it reads is a Mystery Guest for all the tests: only this smell looks at it
                    if (testMethods.IsSetupMethod(method)) { MysteryGuestAnalyzer.RegisterAnalysis(symbolStartContext, fileSymbols); }
                    return;
                }

                // Empty Test
                symbolStartContext.RegisterOperationAction(EmptyTestAnalyzer.AnalyzeMethodBodyOperation, OperationKind.MethodBody);

                //Exception Handling
                ExceptionHandlingAnalyzer.RegisterOperationActions(symbolStartContext, exceptionSymbols);
                //Conditional Test
                ConditionalTestAnalyzer.RegisterOperationActions(symbolStartContext);
                //Sleepy Test
                if (sleepyTestWaits.Count > 0)
                {
                    symbolStartContext.RegisterOperationAction(SleepyTestAnalyzer.AnalyzeOperation(sleepyTestWaits, sleepyTestFacts), OperationKind.Invocation, OperationKind.MethodReference);
                }


                //Magic Number
                symbolStartContext.RegisterOperationAction(MagicNumberAnalyzer.AnalyzeInvocation(magicNumberAssertions), OperationKind.Invocation);
                //Redundant Assertions
                symbolStartContext.RegisterOperationAction(RedundantAssertionAnalyzer.AnalyzeInvocations(redundantAssertionAssertions), OperationKind.Invocation);
                //Obvious Fail
                symbolStartContext.RegisterOperationAction(ObviousFailAnalyzer.AnalyzeAssertions(obviousFailAssertions), OperationKind.Invocation);

                //Assertion Roulette
                AssertionRouletteAnalyzer.RegisterTwoPartAnalysis(symbolStartContext, allAssertionMethods);
                //Duplicate Assert
                DuplicateAssertAnalyzer.RegisterTwoPartAnalysis(symbolStartContext, allAssertionMethods);
                //Unknown Test
                UnknownTestAnalyzer.RegisterTwoPartAnalysis(symbolStartContext, allAssertionMethods, expectedExceptionBase);

                //Eager Test
                symbolStartContext.RegisterOperationBlockAction(EagerTestAnalyzer.AnalyzeMethodBody(allAssertionMethods));

                //MysteryGuest
                MysteryGuestAnalyzer.RegisterAnalysis(symbolStartContext, fileSymbols);

            }
            , SymbolKind.Method);

            //Ignored Test
            if (ignoreAttr != null)
            {
                compilationContext.RegisterSymbolAction(IgnoredTestAnalyzer.CheckMethodSymbol(ignoreAttr, testMethods), SymbolKind.Method);
                compilationContext.RegisterSymbolAction(IgnoredTestAnalyzer.CheckTypeSymbol(ignoreAttr, testMethods), SymbolKind.NamedType);
            }
        }

    }
}
