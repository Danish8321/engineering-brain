namespace Atlas.GraphAssembly;

public sealed record ExtractedEdgeFact(
    string FromKind,
    string FromName,
    string EdgeType,
    string ToKind,
    string ToName,
    string SourceFile,
    string Extractor);
