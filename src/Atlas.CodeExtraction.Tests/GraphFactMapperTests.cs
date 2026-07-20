using Atlas.CodeExtraction;
using Atlas.GraphAssembly;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class GraphFactMapperTests
{
    [Fact]
    public void Maps_DotNetType_To_ExtractedFact()
    {
        var types = new[] { new DotNetType("UserService", "UserService.cs", DotNetTypeKind.Class) };

        var facts = GraphFactMapper.ToFacts(types);

        var fact = Assert.Single(facts);
        Assert.Equal("Class", fact.Kind);
        Assert.Equal("UserService", fact.Name);
        Assert.Equal("UserService.cs", fact.SourceFile);
        Assert.Equal("roslyn", fact.Extractor);
    }

    [Fact]
    public void Maps_Controller_Kind_To_Controller_Fact()
    {
        var types = new[] { new DotNetType("UserController", "UserController.cs", DotNetTypeKind.Controller) };

        var facts = GraphFactMapper.ToFacts(types);

        var fact = Assert.Single(facts);
        Assert.Equal("Controller", fact.Kind);
    }

    [Fact]
    public void Maps_SqlTable_To_ExtractedFact()
    {
        var tables = new[] { new SqlTable("Users", "users.sql") };

        var facts = GraphFactMapper.ToFacts(tables);

        var fact = Assert.Single(facts);
        Assert.Equal("Table", fact.Kind);
        Assert.Equal("Users", fact.Name);
        Assert.Equal("users.sql", fact.SourceFile);
        Assert.Equal("scriptdom", fact.Extractor);
    }

    [Fact]
    public void Maps_UIComponent_To_ExtractedFact()
    {
        var components = new[] { new UIComponent("LoginComponent", "login.component.ts") };

        var facts = GraphFactMapper.ToFacts(components);

        var fact = Assert.Single(facts);
        Assert.Equal("UIComponent", fact.Kind);
        Assert.Equal("LoginComponent", fact.Name);
        Assert.Equal("login.component.ts", fact.SourceFile);
        Assert.Equal("tree-sitter", fact.Extractor);
    }

    [Fact]
    public void Maps_DotNetDependency_To_EdgeFact()
    {
        var dependencies = new[] { new DotNetDependency("AuthController", "UserService") };

        var facts = GraphFactMapper.ToEdgeFacts(dependencies, "AuthController.cs");

        var fact = Assert.Single(facts);
        Assert.Equal("Class", fact.FromKind);
        Assert.Equal("AuthController", fact.FromName);
        Assert.Equal("DEPENDS_ON", fact.EdgeType);
        Assert.Equal("Class", fact.ToKind);
        Assert.Equal("UserService", fact.ToName);
        Assert.Equal("AuthController.cs", fact.SourceFile);
        Assert.Equal("roslyn", fact.Extractor);
    }

    [Fact]
    public void Maps_DotNetModuleMembership_To_EdgeFact()
    {
        var memberships = new[] { new DotNetModuleMembership("PaymentService", "Atlas.Payments") };

        var facts = GraphFactMapper.ToEdgeFacts(memberships, "PaymentService.cs");

        var fact = Assert.Single(facts);
        Assert.Equal("Class", fact.FromKind);
        Assert.Equal("PaymentService", fact.FromName);
        Assert.Equal("BELONGS_TO", fact.EdgeType);
        Assert.Equal("Module", fact.ToKind);
        Assert.Equal("Atlas.Payments", fact.ToName);
    }

    [Fact]
    public void Maps_ExternalSystemReference_To_EdgeFact()
    {
        var references = new[] { new ExternalSystemReference("StackExchange.Redis", "Redis") };

        var facts = GraphFactMapper.ToEdgeFacts(references, "Atlas.Api.csproj");

        var fact = Assert.Single(facts);
        Assert.Equal("Package", fact.FromKind);
        Assert.Equal("StackExchange.Redis", fact.FromName);
        Assert.Equal("CALLS_EXTERNAL", fact.EdgeType);
        Assert.Equal("ExternalSystem", fact.ToKind);
        Assert.Equal("Redis", fact.ToName);
        Assert.Equal("package-allowlist", fact.Extractor);
    }

    [Fact]
    public void Mapped_Edge_Facts_Assemble_Into_Graph_Edges()
    {
        var dependencies = new[] { new DotNetDependency("AuthController", "UserService") };
        var edgeFacts = GraphFactMapper.ToEdgeFacts(dependencies, "AuthController.cs");

        var edges = GraphAssembler.AssembleEdges(edgeFacts);

        var edge = Assert.Single(edges);
        Assert.Equal("class:authcontroller", edge.FromCanonicalId);
        Assert.Equal("class:userservice", edge.ToCanonicalId);
    }

    [Fact]
    public void Mapped_Facts_Assemble_Into_Graph_Nodes()
    {
        var types = new[] { new DotNetType("UserService", "UserService.cs", DotNetTypeKind.Class) };
        var tables = new[] { new SqlTable("UserService", "userservice.sql") };

        var facts = GraphFactMapper.ToFacts(types).Concat(GraphFactMapper.ToFacts(tables));
        var nodes = GraphAssembler.Assemble(facts);

        Assert.Equal(2, nodes.Count);
    }
}
