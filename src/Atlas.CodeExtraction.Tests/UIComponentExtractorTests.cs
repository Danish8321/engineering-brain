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

    [Fact]
    public void Ignores_Injectable_Decorator()
    {
        const string source = """
            @Injectable({
              providedIn: 'root'
            })
            export class LoginService {
              login(): void {}
            }
            """;

        var result = UIComponentExtractor.Extract(source, "login.service.ts");

        Assert.Empty(result);
    }

    [Fact]
    public void Extracts_Multiple_Components_From_Same_Source()
    {
        const string source = """
            @Component({
              selector: 'app-login'
            })
            export class LoginComponent {
              login(): void {}
            }

            @Component({
              selector: 'app-logout'
            })
            export class LogoutComponent {
              logout(): void {}
            }
            """;

        var result = UIComponentExtractor.Extract(source, "auth.component.ts");

        Assert.Equal(2, result.Count);
        Assert.Contains(result, c => c.Name == "LoginComponent");
        Assert.Contains(result, c => c.Name == "LogoutComponent");
    }
}
