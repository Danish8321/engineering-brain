namespace Atlas.GraphAssembly;

public sealed record GraphEdge(
    string FromCanonicalId,
    string EdgeType,
    string ToCanonicalId,
    IReadOnlyList<Provenance> Provenance);
