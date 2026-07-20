namespace Atlas.CodeExtraction;

public enum DotNetTypeKind
{
    Class,
    Controller,
}

public sealed record DotNetType(string Name, string FilePath, DotNetTypeKind Kind);
