using Atlas.CodeExtraction;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class SqlTableExtractorTests
{
    [Fact]
    public void Extracts_Single_Table()
    {
        const string source = """
            CREATE TABLE Users (
                Id INT PRIMARY KEY,
                Email NVARCHAR(256) NOT NULL
            );
            """;

        var result = SqlTableExtractor.Extract(source, "users.sql");

        var table = Assert.Single(result);
        Assert.Equal("Users", table.Name);
        Assert.Equal("users.sql", table.FilePath);
    }

    [Fact]
    public void Extracts_Multiple_Tables_From_Same_Script()
    {
        const string source = """
            CREATE TABLE Users (
                Id INT PRIMARY KEY
            );

            CREATE TABLE AuditLog (
                Id INT PRIMARY KEY,
                UserId INT NOT NULL
            );
            """;

        var result = SqlTableExtractor.Extract(source, "identity.sql");

        Assert.Equal(2, result.Count);
        Assert.Contains(result, t => t.Name == "Users");
        Assert.Contains(result, t => t.Name == "AuditLog");
    }

    [Fact]
    public void Ignores_Non_Table_Statements()
    {
        const string source = """
            CREATE VIEW ActiveUsers AS SELECT * FROM Users WHERE Active = 1;
            """;

        var result = SqlTableExtractor.Extract(source, "views.sql");

        Assert.Empty(result);
    }
}
