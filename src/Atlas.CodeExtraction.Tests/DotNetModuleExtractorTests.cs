using Atlas.CodeExtraction;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class DotNetModuleExtractorTests
{
    [Fact]
    public void Extracts_Membership_From_File_Scoped_Namespace()
    {
        const string source = """
            namespace Atlas.Payments;

            public class PaymentService {}
            """;

        var result = DotNetModuleExtractor.Extract(source);

        var membership = Assert.Single(result);
        Assert.Equal("PaymentService", membership.ClassName);
        Assert.Equal("Atlas.Payments", membership.ModuleName);
    }

    [Fact]
    public void Extracts_Membership_From_Block_Namespace()
    {
        const string source = """
            namespace Atlas.Payments
            {
                public class PaymentService {}
            }
            """;

        var result = DotNetModuleExtractor.Extract(source);

        var membership = Assert.Single(result);
        Assert.Equal("PaymentService", membership.ClassName);
        Assert.Equal("Atlas.Payments", membership.ModuleName);
    }

    [Fact]
    public void Extracts_Membership_For_Multiple_Classes_In_Same_Namespace()
    {
        const string source = """
            namespace Atlas.Payments;

            public class PaymentService {}
            public class RefundService {}
            """;

        var result = DotNetModuleExtractor.Extract(source);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, m => m.ClassName == "PaymentService" && m.ModuleName == "Atlas.Payments");
        Assert.Contains(result, m => m.ClassName == "RefundService" && m.ModuleName == "Atlas.Payments");
    }

    [Fact]
    public void Returns_Empty_When_No_Namespace_Declared()
    {
        const string source = """
            public class PaymentService {}
            """;

        var result = DotNetModuleExtractor.Extract(source);

        Assert.Empty(result);
    }
}
