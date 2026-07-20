namespace Atlas.GraphAssembly;

public static class GraphAssembler
{
    public static IReadOnlyList<GraphNode> Assemble(IEnumerable<ExtractedFact> facts)
    {
        return facts
            .GroupBy(f => (f.Kind, f.Name))
            .Select(group => new GraphNode(
                CanonicalId: $"{group.Key.Kind.ToLowerInvariant()}:{group.Key.Name.ToLowerInvariant()}",
                Kind: group.Key.Kind,
                Name: group.Key.Name,
                Provenance: group.Select(f => new Provenance(f.SourceFile, f.Extractor)).ToList()))
            .ToList();
    }
}
