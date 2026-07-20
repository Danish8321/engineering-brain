using Atlas.CodeExtraction;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class DotNetTypeExtractorTests
{
    [Fact]
    public void Extracts_Plain_Class()
    {
        const string source = """
            namespace Identity;

            public class JwtValidationMiddleware
            {
                public void Invoke() { }
            }
            """;

        var result = DotNetTypeExtractor.Extract(source, "JwtValidationMiddleware.cs");

        var type = Assert.Single(result);
        Assert.Equal("JwtValidationMiddleware", type.Name);
        Assert.Equal("JwtValidationMiddleware.cs", type.FilePath);
        Assert.Equal(DotNetTypeKind.Class, type.Kind);
    }

    [Fact]
    public void Classifies_ControllerBase_Subclass_As_Controller()
    {
        const string source = """
            namespace Payments;

            public class CircleWebhookController : ControllerBase
            {
                public void Handle() { }
            }
            """;

        var result = DotNetTypeExtractor.Extract(source, "CircleWebhookController.cs");

        var type = Assert.Single(result);
        Assert.Equal("CircleWebhookController", type.Name);
        Assert.Equal(DotNetTypeKind.Controller, type.Kind);
    }

    [Fact]
    public void Extracts_Multiple_Types_From_Same_File()
    {
        const string source = """
            namespace Identity;

            public class UserService { }

            public class AuthController : Controller { }
            """;

        var result = DotNetTypeExtractor.Extract(source, "Identity.cs");

        Assert.Equal(2, result.Count);
        Assert.Contains(result, t => t.Name == "UserService" && t.Kind == DotNetTypeKind.Class);
        Assert.Contains(result, t => t.Name == "AuthController" && t.Kind == DotNetTypeKind.Controller);
    }
}
