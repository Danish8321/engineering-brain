using Atlas.CodeExtraction;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class ExternalSystemExtractorTests
{
    [Fact]
    public void Maps_Known_Package_To_External_System()
    {
        var result = ExternalSystemExtractor.Extract(new[] { "StackExchange.Redis" });

        var reference = Assert.Single(result);
        Assert.Equal("StackExchange.Redis", reference.PackageName);
        Assert.Equal("Redis", reference.ExternalSystemName);
    }

    [Fact]
    public void Ignores_Unknown_Packages()
    {
        var result = ExternalSystemExtractor.Extract(new[] { "Newtonsoft.Json" });

        Assert.Empty(result);
    }

    [Fact]
    public void Maps_Multiple_Known_Packages()
    {
        var result = ExternalSystemExtractor.Extract(new[] { "StackExchange.Redis", "RabbitMQ.Client", "Newtonsoft.Json" });

        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.ExternalSystemName == "Redis");
        Assert.Contains(result, r => r.ExternalSystemName == "RabbitMQ");
    }

    [Fact]
    public void Package_Name_Match_Is_Case_Insensitive()
    {
        var result = ExternalSystemExtractor.Extract(new[] { "stackexchange.redis" });

        var reference = Assert.Single(result);
        Assert.Equal("Redis", reference.ExternalSystemName);
    }
}
