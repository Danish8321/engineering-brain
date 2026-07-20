using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Atlas.CodeExtraction;

public static class DotNetDependencyExtractor
{
    public static IReadOnlyList<DotNetDependency> Extract(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        var root = tree.GetCompilationUnitRoot();

        var classDeclarations = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToList();
        var declaredTypeNames = classDeclarations.Select(c => c.Identifier.Text).ToHashSet();

        var edges = new HashSet<DotNetDependency>();

        foreach (var classDeclaration in classDeclarations)
        {
            var from = classDeclaration.Identifier.Text;

            var fieldTypes = classDeclaration.Members
                .OfType<FieldDeclarationSyntax>()
                .Select(f => f.Declaration.Type.ToString());

            var constructorParameterTypes = classDeclaration.Members
                .OfType<ConstructorDeclarationSyntax>()
                .SelectMany(c => c.ParameterList.Parameters)
                .Select(p => p.Type?.ToString())
                .OfType<string>();

            foreach (var to in fieldTypes.Concat(constructorParameterTypes))
            {
                if (to != from && declaredTypeNames.Contains(to))
                {
                    edges.Add(new DotNetDependency(from, to));
                }
            }
        }

        return edges.ToList();
    }
}
