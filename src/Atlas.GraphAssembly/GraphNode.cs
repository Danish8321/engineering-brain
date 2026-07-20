namespace Atlas.GraphAssembly;

public sealed record GraphNode(string CanonicalId, string Kind, string Name, IReadOnlyList<Provenance> Provenance);
