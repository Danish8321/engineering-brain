namespace Atlas.Ingestion;

public sealed record CommitInfo(string Sha, string Author, DateTimeOffset Timestamp, string Message);

public sealed record RepositoryMetadata(
    IReadOnlyList<string> Branches,
    IReadOnlyList<CommitInfo> Commits,
    IReadOnlyList<string> FileInventory);
