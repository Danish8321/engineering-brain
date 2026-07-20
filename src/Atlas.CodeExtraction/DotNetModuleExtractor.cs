using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Atlas.CodeExtraction;

public static class DotNetModuleExtractor
{
    public static IReadOnlyList<DotNetModuleMembership> Extract(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        var root = tree.GetCompilationUnitRoot();

        var results = new List<DotNetModuleMembership>();

        var fileScopedNamespace = root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>().FirstOrDefault();
        if (fileScopedNamespace is not null)
        {
            var moduleName = fileScopedNamespace.Name.ToString();
            foreach (var classDeclaration in fileScopedNamespace.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                results.Add(new DotNetModuleMembership(classDeclaration.Identifier.Text, moduleName));
            }

            return results;
        }

        foreach (var namespaceDeclaration in root.DescendantNodes().OfType<NamespaceDeclarationSyntax>())
        {
            var moduleName = namespaceDeclaration.Name.ToString();
            foreach (var classDeclaration in namespaceDeclaration.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                results.Add(new DotNetModuleMembership(classDeclaration.Identifier.Text, moduleName));
            }
        }

        return results;
    }
}
