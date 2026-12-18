using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Irrigacao.Arquitetura.Tests;

public sealed class ApiSourceNamespaceTests
{
    private const string SourceFolder = "src";
    private const string RootNamespace = "Irrigacao.Api";
    private const string TopLevelStatementsFile = "src/Program.cs";
    private static readonly string[] FoldersOutsideNamespace = ["Commands", "Queries"];

    [Fact]
    public void Namespace_espelha_a_pasta_sem_commands_e_queries()
    {
        var violations = RepositoryRoot
            .SourceFiles(SourceFolder)
            .Select(RepositoryRoot.RelativePath)
            .Where(file => file != TopLevelStatementsFile)
            .Select(file =>
                (File: file, Expected: ExpectedNamespace(file), Declared: DeclaredNamespaces(file))
            )
            .Where(source => source.Declared is not [var declared] || declared != source.Expected)
            .Select(source =>
                $"{source.File}: declara [{string.Join(", ", source.Declared)}], esperado {source.Expected}"
            )
            .ToList();

        Assert.True(
            violations.Count == 0,
            $"O namespace deve espelhar a pasta (Princípio III):{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }

    private static string ExpectedNamespace(string relativeFile)
    {
        var folders = relativeFile
            .Split('/')
            .Skip(1)
            .SkipLast(1)
            .Where(folder => !FoldersOutsideNamespace.Contains(folder));
        return string.Join('.', folders.Prepend(RootNamespace));
    }

    private static IReadOnlyList<string> DeclaredNamespaces(string relativeFile)
    {
        var source = File.ReadAllText(Path.Combine(RepositoryRoot.Path, relativeFile));
        return CSharpSyntaxTree
            .ParseText(source)
            .GetRoot()
            .DescendantNodes()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .Select(FullName)
            .ToList();
    }

    private static string FullName(BaseNamespaceDeclarationSyntax declaration) =>
        string.Join(
            '.',
            declaration
                .AncestorsAndSelf()
                .OfType<BaseNamespaceDeclarationSyntax>()
                .Reverse()
                .Select(namespaceDeclaration => namespaceDeclaration.Name.ToString())
        );
}
