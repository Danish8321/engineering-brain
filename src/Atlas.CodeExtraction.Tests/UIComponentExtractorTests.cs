using Atlas.CodeExtraction;
using Xunit;

namespace Atlas.CodeExtraction.Tests;

public class UIComponentExtractorTests
{
    [Fact]
    public void Extracts_Component_Class_From_Angular_Source()
    {
        const string source = """
            @Component({
              selector: 'app-login',
              templateUrl: './login.component.html'
            })
            export class LoginComponent {
              login(): void {}
            }
            """;

        var result = UIComponentExtractor.Extract(source, "login.component.ts");

        var component = Assert.Single(result);
        Assert.Equal("LoginComponent", component.Name);
        Assert.Equal("login.component.ts", component.FilePath);
    }

    [Fact]
    public void Ignores_Classes_Without_Component_Decorator()
    {
        const string source = """
            export class LoginService {
              login(): void {}
            }
            """;

        var result = UIComponentExtractor.Extract(source, "login.service.ts");

        Assert.Empty(result);
    }
}
