using System.Runtime.CompilerServices;

namespace Irrigacao.Integracao.Tests.Contrato;

public static class Snapshot
{
    public const string VariavelDeAtualizacao = "ATUALIZAR_SNAPSHOTS";

    public static void Conferir(string nome, string atual) =>
        Conferir(
            Path.Combine(PastaDoHelper(), "Snapshots"),
            nome,
            atual,
            Environment.GetEnvironmentVariable(VariavelDeAtualizacao) == "1"
        );

    public static void Conferir(string pasta, string nome, string atual, bool atualizar)
    {
        var caminho = Path.Combine(pasta, $"{nome}.json");
        var texto = atual.ReplaceLineEndings("\n");

        if (atualizar)
        {
            Directory.CreateDirectory(pasta);
            File.WriteAllText(caminho, texto);
            return;
        }

        var esperado = File.Exists(caminho)
            ? File.ReadAllText(caminho).ReplaceLineEndings("\n")
            : string.Empty;

        if (esperado != texto)
        {
            Assert.Fail(
                $"O snapshot {caminho} não confere. Para aceitar a mudança, rode os testes com {VariavelDeAtualizacao}=1 e revise o diff.{Environment.NewLine}Esperado:{Environment.NewLine}{esperado}{Environment.NewLine}Atual:{Environment.NewLine}{texto}"
            );
        }
    }

    private static string PastaDoHelper([CallerFilePath] string arquivo = "") =>
        Path.GetDirectoryName(arquivo)!;
}
