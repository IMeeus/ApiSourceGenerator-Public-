using System.Runtime.CompilerServices;
using VerifyTests;

namespace Protime.SourceGenerators.Analyzers.Tests
{
    public class ModuleInitializer
    {
        [ModuleInitializer]
        public static void Init() => VerifySourceGenerators.Initialize();
    }
}
