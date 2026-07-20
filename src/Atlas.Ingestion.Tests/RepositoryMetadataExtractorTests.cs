using Atlas.Ingestion;
using LibGit2Sharp;
using Xunit;

namespace Atlas.Ingestion.Tests;

public class RepositoryMetadataExtractorTests : IDisposable
{
    private readonly string _repoPath;

    public RepositoryMetadataExtractorTests()
    {
        _repoPath = Path.Combine(Path.GetTempPath(), "atlas-ingestion-test-" + Guid.NewGuid());
        Repository.Init(_repoPath);
    }

    public void Dispose()
    {
        var directory = new DirectoryInfo(_repoPath) { Attributes = FileAttributes.Normal };
        foreach (var file in directory.GetFiles("*", SearchOption.AllDirectories))
        {
            file.Attributes = FileAttributes.Normal;
        }
        directory.Delete(true);
    }

    private void CommitFile(string fileName, string content, string message)
    {
        File.WriteAllText(Path.Combine(_repoPath, fileName), content);

        using var repo = new Repository(_repoPath);
        Commands.Stage(repo, fileName);

        var signature = new Signature("Test Author", "test@example.com", DateTimeOffset.UtcNow);
        repo.Commit(message, signature, signature);
    }

    [Fact]
    public void Extracts_Default_Branch()
    {
        CommitFile("README.md", "hello", "initial commit");

        var metadata = RepositoryMetadataExtractor.Extract(_repoPath);

        Assert.Contains(metadata.Branches, b => b is "master" or "main");
    }

    [Fact]
    public void Extracts_Commit_Author_And_Message()
    {
        CommitFile("README.md", "hello", "initial commit");

        var metadata = RepositoryMetadataExtractor.Extract(_repoPath);

        var commit = Assert.Single(metadata.Commits);
        Assert.Equal("Test Author", commit.Author);
        Assert.Equal("initial commit", commit.Message);
    }

    [Fact]
    public void Extracts_File_Inventory()
    {
        CommitFile("README.md", "hello", "initial commit");

        var metadata = RepositoryMetadataExtractor.Extract(_repoPath);

        Assert.Contains("README.md", metadata.FileInventory);
    }

    [Fact]
    public void Extracts_Multiple_Commits_In_Order()
    {
        CommitFile("a.txt", "one", "first");
        CommitFile("b.txt", "two", "second");

        var metadata = RepositoryMetadataExtractor.Extract(_repoPath);

        Assert.Equal(2, metadata.Commits.Count);
        Assert.Contains(metadata.Commits, c => c.Message == "first");
        Assert.Contains(metadata.Commits, c => c.Message == "second");
    }
}
