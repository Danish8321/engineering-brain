namespace Atlas.GraphAssembly;

public static class GraphAssembler
{
    public static IReadOnlyList<GraphNode> Assemble(IEnumerable<ExtractedFact> facts)
    {
        return facts
            .GroupBy(f => (f.Kind, f.Name))
            .Select(group => new GraphNode(
                CanonicalId: CanonicalId(group.Key.Kind, group.Key.Name),
                Kind: group.Key.Kind,
                Name: group.Key.Name,
                Provenance: group.Select(f => new Provenance(f.SourceFile, f.Extractor)).ToList()))
            .ToList();
    }

    public static IReadOnlyList<GraphEdge> AssembleEdges(IEnumerable<ExtractedEdgeFact> facts)
    {
        return facts
            .GroupBy(f => (
                From: CanonicalId(f.FromKind, f.FromName),
                f.EdgeType,
                To: CanonicalId(f.ToKind, f.ToName)))
            .Select(group => new GraphEdge(
                FromCanonicalId: group.Key.From,
                EdgeType: group.Key.EdgeType,
                ToCanonicalId: group.Key.To,
                Provenance: group.Select(f => new Provenance(f.SourceFile, f.Extractor)).ToList()))
            .ToList();
    }

    private static string CanonicalId(string kind, string name) => $"{kind.ToLowerInvariant()}:{name.ToLowerInvariant()}";
}
