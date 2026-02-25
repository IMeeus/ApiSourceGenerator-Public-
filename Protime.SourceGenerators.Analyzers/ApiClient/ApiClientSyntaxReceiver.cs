using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Protime.SourceGenerators.Analyzers.ApiClient
{
    internal class ApiClientSyntaxReceiver : ISyntaxReceiver
    {
        private const string ATTRIBUTE_NAME = "ApiClient";

        private readonly Regex _regex = new(@"(\w+)<(\w+)>");

        public List<ApiClientMatch> Candidates { get; } = [];

        public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
        {
            if (syntaxNode is not ClassDeclarationSyntax classDeclaration) return;

            var attributeMatch = FindAttributeMatch(classDeclaration);
            if (!attributeMatch.Success) return;

            string attributeName = attributeMatch.Groups[1].Value;
            if (attributeName != ATTRIBUTE_NAME) return;

            string interfaceName = attributeMatch.Groups[2].Value;
            string className = classDeclaration.Identifier.Text;

            Candidates.Add(new ApiClientMatch(classDeclaration, className, interfaceName));
        }

        private Match FindAttributeMatch(ClassDeclarationSyntax classDeclaration)
        {
            foreach (var attributeList in classDeclaration.AttributeLists)
            {
                foreach (var attribute in attributeList.Attributes)
                {
                    var match = _regex.Match(attribute.Name.ToString());
                    if (!match.Success) continue;
                    return match;
                }
            }
            return Match.Empty;
        }
    }

    public class ApiClientMatch
    {
        public ClassDeclarationSyntax ClassDeclaration { get; set; }
        public string ClassName { get; set; }
        public string InterfaceName { get; set; }

        public ApiClientMatch(
            ClassDeclarationSyntax classDeclaration,
            string className,
            string interfaceName)
        {
            ClassDeclaration = classDeclaration;
            ClassName = className;
            InterfaceName = interfaceName;
        }
    }
}