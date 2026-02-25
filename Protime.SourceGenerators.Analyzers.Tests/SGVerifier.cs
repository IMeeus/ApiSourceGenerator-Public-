using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using VerifyXunit;

namespace Protime.SourceGenerators.Analyzers.Tests
{
    public class SGVerifier
    {
        private readonly CSharpGeneratorDriver _driver;

        public SGVerifier(ISourceGenerator sourceGenerator)
        {
            _driver = CSharpGeneratorDriver.Create(sourceGenerator);
        }

        public async Task Verify(string fileName)
        {
            var result = _driver
                .RunGenerators(CreateCompilation(fileName))
                .GetRunResult()
                .Results
                .Single();

            var source = Assert.Single(result.GeneratedSources);

            await Verifier.Verify(source.SourceText);
        }

        private static CSharpCompilation CreateCompilation(string fileName)
        {
            var source = ReadTestFile(fileName);

            return CSharpCompilation.Create("compilation",
                [
                    CSharpSyntaxTree.ParseText(source)
                ],
                [
                    //MetadataReference.CreateFromFile(typeof(Binder).GetTypeInfo().Assembly.Location),
                    //CreateProjectReference("Protime.SourceGenerators.Utils")
                ],
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        }

        private static string ReadTestFile(string fileName, [CallerFilePath] string callPath = null)
        {
            var filePath = Path.Combine(
                Path.GetDirectoryName(callPath),
                "TestFiles",
                fileName);

            return File.ReadAllText(filePath);
        }

        private static PortableExecutableReference CreateProjectReference(string projectName, [CallerFilePath] string callPath = null)
        {
            var dllPath = Path.Combine(
                Path.GetDirectoryName(callPath),
                "..",
                projectName,
                "bin",
                "Debug",
                "netstandard2.0",
                $"{projectName}.dll");

            return MetadataReference.CreateFromFile(dllPath);
        }
    }
}