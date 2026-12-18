using Xunit.Sdk;

namespace Irrigacao.Integracao.Tests.Contrato;

public sealed class SnapshotTests : IDisposable
{
    private readonly string pasta = Path.Combine(
        Path.GetTempPath(),
        $"snapshots-{Guid.NewGuid():N}"
    );

    public SnapshotTests() => Directory.CreateDirectory(pasta);

    public void Dispose() => Directory.Delete(pasta, recursive: true);

    [Fact]
    public void Texto_diferente_do_snapshot_falha_mostrando_os_dois_textos()
    {
        File.WriteAllText(Path.Combine(pasta, "Evento.json"), "{\"nome\":1}\n");

        var falha = Assert.Throws<FailException>(() =>
            Snapshot.Conferir(pasta, "Evento", "{\"outroNome\":1}\n", atualizar: false)
        );

        Assert.Contains("{\"nome\":1}", falha.Message);
        Assert.Contains("{\"outroNome\":1}", falha.Message);
    }

    [Fact]
    public void Snapshot_ausente_falha()
    {
        Assert.Throws<FailException>(() =>
            Snapshot.Conferir(pasta, "Ausente", "{}\n", atualizar: false)
        );
    }

    [Fact]
    public void Atualizar_snapshots_reescreve_o_arquivo()
    {
        File.WriteAllText(Path.Combine(pasta, "Evento.json"), "{\"nome\":1}\n");

        Snapshot.Conferir(pasta, "Evento", "{\"outroNome\":1}\n", atualizar: true);

        Assert.Equal("{\"outroNome\":1}\n", File.ReadAllText(Path.Combine(pasta, "Evento.json")));
        Snapshot.Conferir(pasta, "Evento", "{\"outroNome\":1}\n", atualizar: false);
    }
}
