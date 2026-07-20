using Atlas.GraphAssembly;

namespace Atlas.CodeExtraction;

public static class GraphFactMapper
{
    public static IReadOnlyList<ExtractedFact> ToFacts(IReadOnlyList<DotNetType> types)
    {
        return types
            .Select(t => new ExtractedFact(t.Kind.ToString(), t.Name, t.FilePath, "roslyn"))
            .ToList();
    }

    public static IReadOnlyList<ExtractedFact> ToFacts(IReadOnlyList<SqlTable> tables)
    {
        return tables
            .Select(t => new ExtractedFact("Table", t.Name, t.FilePath, "scriptdom"))
            .ToList();
    }

    public static IReadOnlyList<ExtractedFact> ToFacts(IReadOnlyList<UIComponent> components)
    {
        return components
            .Select(c => new ExtractedFact("UIComponent", c.Name, c.FilePath, "tree-sitter"))
            .ToList();
    }

    public static IReadOnlyList<ExtractedEdgeFact> ToEdgeFacts(IReadOnlyList<DotNetDependency> dependencies, string filePath)
    {
        return dependencies
            .Select(d => new ExtractedEdgeFact("Class", d.From, "DEPENDS_ON", "Class", d.To, filePath, "roslyn"))
            .ToList();
    }

    public static IReadOnlyList<ExtractedEdgeFact> ToEdgeFacts(IReadOnlyList<DotNetModuleMembership> memberships, string filePath)
    {
        return memberships
            .Select(m => new ExtractedEdgeFact("Class", m.ClassName, "BELONGS_TO", "Module", m.ModuleName, filePath, "roslyn"))
            .ToList();
    }

    public static IReadOnlyList<ExtractedEdgeFact> ToEdgeFacts(IReadOnlyList<ExternalSystemReference> references, string filePath)
    {
        return references
            .Select(r => new ExtractedEdgeFact("Package", r.PackageName, "CALLS_EXTERNAL", "ExternalSystem", r.ExternalSystemName, filePath, "package-allowlist"))
            .ToList();
    }
}
