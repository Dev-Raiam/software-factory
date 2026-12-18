namespace Irrigacao.Arquitetura.Tests;

public sealed class CommentDetectorTests
{
    [Fact]
    public void Comentario_de_linha_e_detectado()
    {
        const string source = "class A\n{\n    int x; // nota\n}\n";

        Assert.Equal([3], CommentDetector.FindCommentLines(source));
    }

    [Fact]
    public void Comentario_de_bloco_e_detectado()
    {
        const string source = "class A\n{\n    /* nota */\n    int x;\n}\n";

        Assert.Equal([3], CommentDetector.FindCommentLines(source));
    }

    [Fact]
    public void Comentario_de_documentacao_de_linha_e_detectado()
    {
        const string source = "/// <summary>nota</summary>\nclass A { }\n";

        Assert.Equal([1], CommentDetector.FindCommentLines(source));
    }

    [Fact]
    public void Comentario_de_documentacao_de_bloco_e_detectado()
    {
        const string source = "/** <summary>nota</summary> */\nclass A { }\n";

        Assert.Equal([1], CommentDetector.FindCommentLines(source));
    }

    [Fact]
    public void Diretivas_de_compilacao_nao_sao_comentarios()
    {
        const string source =
            "#pragma warning disable CS0168\n#region Grupo\n#if DEBUG\nclass A { }\n#endif\n#endregion\n";

        Assert.Empty(CommentDetector.FindCommentLines(source));
    }

    [Fact]
    public void Url_em_literal_de_string_nao_e_comentario()
    {
        const string source = "class A\n{\n    string url = \"http://localhost/health\";\n}\n";

        Assert.Empty(CommentDetector.FindCommentLines(source));
    }
}
