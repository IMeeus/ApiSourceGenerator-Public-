using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;

namespace Protime.SourceGenerators.Analyzers.ApiClient
{
    [Generator]
    public class ApiClientSourceGenerator : ISourceGenerator
    {
        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new ApiClientSyntaxReceiver());
        }

        public void Execute(GeneratorExecutionContext context)
        {
            if (context.SyntaxReceiver is not ApiClientSyntaxReceiver receiver || receiver.Candidates.Count == 0) return;

            var vNamespace = GetNameSpace(context, receiver.Candidates);

            context.AddSource($"{vNamespace}.g", ApiClientSourceCode.Render(context, vNamespace, receiver.Candidates));
        }

        private static string GetNameSpace(GeneratorExecutionContext context, List<ApiClientMatch> apiClients)
        {
            return context.Compilation
                .GetSymbolsWithName(apiClients.First().ClassName)
                .Single()
                .ContainingNamespace
                .ToDisplayString();
        }
    }
}