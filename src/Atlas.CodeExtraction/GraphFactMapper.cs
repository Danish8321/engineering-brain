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
}
