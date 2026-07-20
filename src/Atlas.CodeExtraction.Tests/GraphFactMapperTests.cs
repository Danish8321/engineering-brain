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
    public void Mapped_Facts_Assemble_Into_Graph_Nodes()
    {
        var types = new[] { new DotNetType("UserService", "UserService.cs", DotNetTypeKind.Class) };
        var tables = new[] { new SqlTable("UserService", "userservice.sql") };

        var facts = GraphFactMapper.ToFacts(types).Concat(GraphFactMapper.ToFacts(tables));
        var nodes = GraphAssembler.Assemble(facts);

        Assert.Equal(2, nodes.Count);
    }
}
