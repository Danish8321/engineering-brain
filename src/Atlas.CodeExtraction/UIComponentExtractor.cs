using TreeSitter;

namespace Atlas.CodeExtraction;

public static class UIComponentExtractor
{
    private const string QuerySource = """
        (export_statement
          decorator: (decorator (call_expression function: (identifier) @decorator_name))
          declaration: (class_declaration name: (type_identifier) @class_name))
        """;

    public static IReadOnlyList<UIComponent> Extract(string source, string filePath)
    {
        using var language = new Language("TypeScript");
        using var parser = new Parser(language);
        using var tree = parser.Parse(source)!;
        using var query = new Query(language, QuerySource);

        var results = new List<UIComponent>();
        foreach (var match in query.Execute(tree.RootNode).Matches)
        {
            var decoratorName = match.Captures.First(c => c.Name == "decorator_name").Node.Text;
            var className = match.Captures.First(c => c.Name == "class_name").Node.Text;

            if (decoratorName == "Component")
            {
                results.Add(new UIComponent(className, filePath));
            }
        }

        return results;
    }
}
