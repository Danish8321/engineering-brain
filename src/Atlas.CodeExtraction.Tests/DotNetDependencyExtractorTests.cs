using Atlas.CodeExtraction;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class DotNetDependencyExtractorTests
{
    [Fact]
    public void Extracts_Dependency_From_Constructor_Parameter()
    {
        const string source = """
            public class UserService { }

            public class AuthController
            {
                public AuthController(UserService userService) { }
            }
            """;

        var result = DotNetDependencyExtractor.Extract(source);

        var edge = Assert.Single(result);
        Assert.Equal("AuthController", edge.From);
        Assert.Equal("UserService", edge.To);
    }

    [Fact]
    public void Extracts_Dependency_From_Field_Declaration()
    {
        const string source = """
            public class UserRepository { }

            public class UserService
            {
                private readonly UserRepository _repository;
            }
            """;

        var result = DotNetDependencyExtractor.Extract(source);

        var edge = Assert.Single(result);
        Assert.Equal("UserService", edge.From);
        Assert.Equal("UserRepository", edge.To);
    }

    [Fact]
    public void Ignores_Dependencies_On_Types_Not_Declared_In_Source()
    {
        const string source = """
            public class UserService
            {
                private readonly string _name;
                public UserService(ILogger logger) { }
            }
            """;

        var result = DotNetDependencyExtractor.Extract(source);

        Assert.Empty(result);
    }

    [Fact]
    public void Deduplicates_Repeated_Dependency_Edges()
    {
        const string source = """
            public class UserRepository { }

            public class UserService
            {
                private readonly UserRepository _repository;

                public UserService(UserRepository repository) { }
            }
            """;

        var result = DotNetDependencyExtractor.Extract(source);

        var edge = Assert.Single(result);
        Assert.Equal("UserService", edge.From);
        Assert.Equal("UserRepository", edge.To);
    }
}
