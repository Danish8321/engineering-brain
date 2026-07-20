using LibGit2Sharp;

namespace Atlas.Ingestion;

public static class ChangedFileSetExtractor
{
    public static IReadOnlyList<string> Extract(string localRepoPath, string fromSha, string toSha)
    {
        using var repo = new Repository(localRepoPath);

        var fromCommit = repo.Lookup<Commit>(fromSha);
        var toCommit = repo.Lookup<Commit>(toSha);

        var comparison = repo.Diff.Compare<TreeChanges>(fromCommit.Tree, toCommit.Tree);

        return comparison
            .Select(change => change.Path)
            .Distinct()
            .ToList();
    }
}
