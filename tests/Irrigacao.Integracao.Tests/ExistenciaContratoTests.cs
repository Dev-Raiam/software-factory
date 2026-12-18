using System.Text.Json;
using Irrigacao.Api.Features.Irrigacoes.Response;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Integracao.Tests.Contrato;

namespace Irrigacao.Integracao.Tests;

public sealed class ExistenciaContratoTests
{
    private static readonly JsonSerializerOptions Indentado = new() { WriteIndented = true };

    [Fact]
    public void Existencia_de_irrigacoes_confere_com_o_snapshot()
    {
        var existencia = new Existencia(true);

        Snapshot.Conferir(
            nameof(Existencia),
            JsonSerializer
                .SerializeToNode(existencia, ServiceJsonOptions.Default)!
                .ToJsonString(Indentado) + "\n"
        );
    }
}
