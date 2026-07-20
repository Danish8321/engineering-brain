using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace Atlas.CodeExtraction;

public static class SqlTableExtractor
{
    public static IReadOnlyList<SqlTable> Extract(string source, string filePath)
    {
        var parser = new TSql160Parser(initialQuotedIdentifiers: true);
        using var reader = new StringReader(source);
        var fragment = parser.Parse(reader, out var errors);

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                $"SQL parse error in {filePath}: {string.Join("; ", errors.Select(e => e.Message))}");
        }

        var visitor = new CreateTableVisitor(filePath);
        fragment.Accept(visitor);
        return visitor.Tables;
    }

    private sealed class CreateTableVisitor(string filePath) : TSqlFragmentVisitor
    {
        public List<SqlTable> Tables { get; } = [];

        public override void Visit(CreateTableStatement node)
        {
            var name = node.SchemaObjectName.BaseIdentifier.Value;
            Tables.Add(new SqlTable(name, filePath));
        }
    }
}
