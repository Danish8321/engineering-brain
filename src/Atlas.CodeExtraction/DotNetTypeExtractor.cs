using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Atlas.CodeExtraction;

public static class DotNetTypeExtractor
{
    public static IReadOnlyList<DotNetType> Extract(string source, string filePath)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        var root = tree.GetCompilationUnitRoot();

        var results = new List<DotNetType>();
        foreach (var classDeclaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
        {
            var kind = IsController(classDeclaration) ? DotNetTypeKind.Controller : DotNetTypeKind.Class;
            results.Add(new DotNetType(classDeclaration.Identifier.Text, filePath, kind));
        }

        return results;
    }

    private static bool IsController(ClassDeclarationSyntax classDeclaration)
    {
        if (classDeclaration.BaseList is null)
        {
            return false;
        }

        return classDeclaration.BaseList.Types
            .Select(baseType => baseType.Type.ToString())
            .Any(name => name.Contains("Controller", StringComparison.Ordinal));
    }
}
