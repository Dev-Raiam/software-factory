namespace Irrigacao.Arquitetura.Tests;

public sealed class CommentDetectorRepositoryTests
{
    public static TheoryData<string> CodeFolders => new() { "src", "tests" };

    [Theory]
    [MemberData(nameof(CodeFolders))]
    public void Codigo_csharp_nao_tem_comentarios(string folder)
    {
        var violations = RepositoryRoot
            .SourceFiles(folder)
            .SelectMany(file =>
                CommentDetector
                    .FindCommentLines(File.ReadAllText(file))
                    .Select(line => $"{RepositoryRoot.RelativePath(file)}:{line}")
            )
            .ToList();

        Assert.True(
            violations.Count == 0,
            $"Comentários em código C# são proibidos (Princípio V):{Environment.NewLine}{string.Join(Environment.NewLine, violations)}"
        );
    }
}
