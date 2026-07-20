using Atlas.GraphAssembly;
using Xunit;

namespace Atlas.GraphAssembly.Tests;

public class GraphAssemblerTests
{
    [Fact]
    public void Assembles_Single_Fact_Into_One_Node_With_One_Provenance_Entry()
    {
        var facts = new[]
        {
            new ExtractedFact("Class", "UserService", "UserService.cs", "roslyn"),
        };

        var nodes = GraphAssembler.Assemble(facts);

        var node = Assert.Single(nodes);
        Assert.Equal("Class", node.Kind);
        Assert.Equal("UserService", node.Name);
        var provenance = Assert.Single(node.Provenance);
        Assert.Equal("UserService.cs", provenance.SourceFile);
        Assert.Equal("roslyn", provenance.Extractor);
    }

    [Fact]
    public void Merges_Same_Kind_And_Name_Facts_Into_One_Node()
    {
        var facts = new[]
        {
            new ExtractedFact("Class", "UserService", "UserService.cs", "roslyn"),
            new ExtractedFact("Class", "UserService", "UserServiceDocs.md", "doc"),
        };

        var nodes = GraphAssembler.Assemble(facts);

        var node = Assert.Single(nodes);
        Assert.Equal(2, node.Provenance.Count);
        Assert.Contains(node.Provenance, p => p is { SourceFile: "UserService.cs", Extractor: "roslyn" });
        Assert.Contains(node.Provenance, p => p is { SourceFile: "UserServiceDocs.md", Extractor: "doc" });
    }

    [Fact]
    public void Keeps_Different_Kind_Or_Name_As_Separate_Nodes()
    {
        var facts = new[]
        {
            new ExtractedFact("Class", "UserService", "UserService.cs", "roslyn"),
            new ExtractedFact("Table", "UserService", "userservice.sql", "sql"),
            new ExtractedFact("Class", "OtherService", "OtherService.cs", "roslyn"),
        };

        var nodes = GraphAssembler.Assemble(facts);

        Assert.Equal(3, nodes.Count);
    }

    [Fact]
    public void Assigns_Same_Canonical_Id_To_Same_Kind_And_Name()
    {
        var facts = new[]
        {
            new ExtractedFact("Class", "UserService", "a.cs", "roslyn"),
            new ExtractedFact("Class", "UserService", "b.cs", "roslyn"),
        };

        var nodes = GraphAssembler.Assemble(facts);

        var node = Assert.Single(nodes);
        Assert.Equal("class:userservice", node.CanonicalId);
    }
}
