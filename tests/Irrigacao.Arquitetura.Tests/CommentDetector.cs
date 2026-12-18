using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Irrigacao.Arquitetura.Tests;

internal static class CommentDetector
{
    private static readonly HashSet<SyntaxKind> CommentKinds =
    [
        SyntaxKind.SingleLineCommentTrivia,
        SyntaxKind.MultiLineCommentTrivia,
        SyntaxKind.SingleLineDocumentationCommentTrivia,
        SyntaxKind.MultiLineDocumentationCommentTrivia,
    ];

    public static IReadOnlyList<int> FindCommentLines(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        return tree.GetRoot()
            .DescendantTrivia(descendIntoTrivia: true)
            .Where(trivia => CommentKinds.Contains(trivia.Kind()))
            .Select(trivia => trivia.GetLocation().GetLineSpan().StartLinePosition.Line + 1)
            .ToList();
    }
}
