using Atlas.Ingestion;
using LibGit2Sharp;
using Xunit;

namespace Atlas.Ingestion.Tests;

public class ChangedFileSetExtractorTests : IDisposable
{
    private readonly string _repoPath;

    public ChangedFileSetExtractorTests()
    {
        _repoPath = Path.Combine(Path.GetTempPath(), "atlas-ingestion-diff-test-" + Guid.NewGuid());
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

    private string CommitFile(string fileName, string content, string message)
    {
        File.WriteAllText(Path.Combine(_repoPath, fileName), content);

        using var repo = new Repository(_repoPath);
        Commands.Stage(repo, fileName);

        var signature = new Signature("Test Author", "test@example.com", DateTimeOffset.UtcNow);
        var commit = repo.Commit(message, signature, signature);
        return commit.Sha;
    }

    [Fact]
    public void Returns_Only_Added_File_Between_Two_Commits()
    {
        var firstSha = CommitFile("a.txt", "one", "first");
        var secondSha = CommitFile("b.txt", "two", "second");

        var changedFiles = ChangedFileSetExtractor.Extract(_repoPath, firstSha, secondSha);

        var file = Assert.Single(changedFiles);
        Assert.Equal("b.txt", file);
    }

    [Fact]
    public void Returns_Modified_File_Between_Two_Commits()
    {
        var firstSha = CommitFile("a.txt", "one", "first");
        var secondSha = CommitFile("a.txt", "one-modified", "second");

        var changedFiles = ChangedFileSetExtractor.Extract(_repoPath, firstSha, secondSha);

        var file = Assert.Single(changedFiles);
        Assert.Equal("a.txt", file);
    }

    [Fact]
    public void Returns_Empty_When_No_Changes_Between_Commits()
    {
        var firstSha = CommitFile("a.txt", "one", "first");

        var changedFiles = ChangedFileSetExtractor.Extract(_repoPath, firstSha, firstSha);

        Assert.Empty(changedFiles);
    }

    [Fact]
    public void Ignores_Unchanged_Files_Across_Multiple_Commits()
    {
        var firstSha = CommitFile("a.txt", "one", "first");
        CommitFile("b.txt", "two", "second");
        var thirdSha = CommitFile("c.txt", "three", "third");

        var changedFiles = ChangedFileSetExtractor.Extract(_repoPath, firstSha, thirdSha);

        Assert.Equal(2, changedFiles.Count);
        Assert.Contains("b.txt", changedFiles);
        Assert.Contains("c.txt", changedFiles);
        Assert.DoesNotContain("a.txt", changedFiles);
    }
}
