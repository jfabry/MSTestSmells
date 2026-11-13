using Microsoft.CodeAnalysis.Testing;
using System.Collections.Immutable;
using System.IO;

namespace TestSmells.Test
{
    public class TestSmellReferenceAssembly
    {
        // Microsoft.CodeAnalysis.Testing 1.1.2 only ships ReferenceAssemblies.Net up to Net90, so net10.0 is defined from the
        // Microsoft.NETCore.App.Ref targeting pack directly.
        private static readonly Microsoft.CodeAnalysis.Testing.ReferenceAssemblies Net100 =
            new Microsoft.CodeAnalysis.Testing.ReferenceAssemblies(
                "net10.0",
                new PackageIdentity("Microsoft.NETCore.App.Ref", "10.0.0"),
                Path.Combine("ref", "net10.0"));

        public static Microsoft.CodeAnalysis.Testing.ReferenceAssemblies Assemblies()
        {
            return Net100
                .AddPackages(ImmutableArray.Create(new PackageIdentity("MSTest.TestFramework", "3.1.1")))
                .AddAssemblies(ImmutableArray.Create("Microsoft.VisualStudio.UnitTesting"));
        }
    }
}
