using LibGit2Sharp;

namespace Atlas.Ingestion;

public static class RepositoryMetadataExtractor
{
    public static RepositoryMetadata Extract(string localRepoPath)
    {
        using var repo = new Repository(localRepoPath);

        var branches = repo.Branches
            .Select(b => b.FriendlyName)
            .ToList();

        var commits = repo.Commits
            .Select(c => new CommitInfo(c.Sha, c.Author.Name, c.Author.When, c.MessageShort))
            .ToList();

        var fileInventory = repo.Index
            .Select(entry => entry.Path)
            .ToList();

        return new RepositoryMetadata(branches, commits, fileInventory);
    }
}
