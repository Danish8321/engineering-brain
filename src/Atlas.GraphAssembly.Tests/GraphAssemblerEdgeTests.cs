using Atlas.GraphAssembly;
using Xunit;

namespace Atlas.GraphAssembly.Tests;

public class GraphAssemblerEdgeTests
{
    [Fact]
    public void Assembles_Single_Edge_Fact_Into_One_Edge()
    {
        var facts = new[]
        {
            new ExtractedEdgeFact("Class", "AuthController", "DEPENDS_ON", "Class", "UserService", "AuthController.cs", "roslyn"),
        };

        var edges = GraphAssembler.AssembleEdges(facts);

        var edge = Assert.Single(edges);
        Assert.Equal("class:authcontroller", edge.FromCanonicalId);
        Assert.Equal("DEPENDS_ON", edge.EdgeType);
        Assert.Equal("class:userservice", edge.ToCanonicalId);
        var provenance = Assert.Single(edge.Provenance);
        Assert.Equal("AuthController.cs", provenance.SourceFile);
        Assert.Equal("roslyn", provenance.Extractor);
    }

    [Fact]
    public void Merges_Same_Edge_From_Multiple_Facts()
    {
        var facts = new[]
        {
            new ExtractedEdgeFact("Class", "UserService", "DEPENDS_ON", "Class", "UserRepository", "a.cs", "roslyn"),
            new ExtractedEdgeFact("Class", "UserService", "DEPENDS_ON", "Class", "UserRepository", "b.cs", "roslyn"),
        };

        var edges = GraphAssembler.AssembleEdges(facts);

        var edge = Assert.Single(edges);
        Assert.Equal(2, edge.Provenance.Count);
    }

    [Fact]
    public void Keeps_Different_Edge_Types_As_Separate_Edges()
    {
        var facts = new[]
        {
            new ExtractedEdgeFact("Class", "UserService", "DEPENDS_ON", "Class", "UserRepository", "a.cs", "roslyn"),
            new ExtractedEdgeFact("Class", "UserService", "BELONGS_TO", "Module", "Atlas.Users", "a.cs", "roslyn"),
        };

        var edges = GraphAssembler.AssembleEdges(facts);

        Assert.Equal(2, edges.Count);
    }
}
