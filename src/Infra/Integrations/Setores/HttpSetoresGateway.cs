using Irrigacao.Api.Infra.Json;

namespace Irrigacao.Api.Infra.Integrations.Setores;

internal sealed partial class HttpSetoresGateway(
    HttpClient httpClient,
    ILogger<HttpSetoresGateway> logger
) : ISetoresGateway
{
    public async Task<VerificacaoVinculos> VerificarVinculosAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    )
    {
        var verificacao = await httpClient.VerificarVinculosAsync(
            contaId,
            irrigacaoId,
            cancellationToken
        );
        if (verificacao == VerificacaoVinculos.NaoVerificado)
        {
            LogVinculosNaoVerificados(logger, irrigacaoId);
        }

        return verificacao;
    }

    public async Task<ConsultaConsolidadoSetores> ObterConsolidadoAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    )
    {
        var consolidados = await ConsultarConsolidadosAsync(
            contaId,
            [irrigacaoId],
            cancellationToken
        );

        var consulta = consolidados[irrigacaoId];
        if (!consulta.Disponivel)
        {
            LogConsolidadoIndisponivel(logger, irrigacaoId);
        }

        return consulta;
    }

    public async Task<IReadOnlyDictionary<Guid, ConsultaConsolidadoSetores>> ObterConsolidadosAsync(
        Guid contaId,
        IReadOnlyCollection<Guid> irrigacaoIds,
        CancellationToken cancellationToken
    )
    {
        List<Guid> ids = [.. irrigacaoIds.Distinct()];
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, ConsultaConsolidadoSetores>();
        }

        var consolidados = await ConsultarConsolidadosAsync(contaId, ids, cancellationToken);

        var indisponiveis = consolidados.Values.Count(consulta => !consulta.Disponivel);
        if (indisponiveis > 0)
        {
            LogConsolidadosIndisponiveis(logger, indisponiveis, ids.Count);
        }

        return consolidados;
    }

    private async Task<Dictionary<Guid, ConsultaConsolidadoSetores>> ConsultarConsolidadosAsync(
        Guid contaId,
        List<Guid> irrigacaoIds,
        CancellationToken cancellationToken
    )
    {
        var response = await httpClient.SendForJsonAsync<ConsolidadoSetoresResponse>(
            HttpMethod.Post,
            $"v1/contas/{contaId}/irrigacoes/consolidado",
            JsonContent.Create(
                new ConsolidadoSetoresRequest { IrrigacaoIds = irrigacaoIds },
                options: ServiceJsonOptions.Default
            ),
            cancellationToken
        );

        var recebidos = response?.ToConsultasPorIrrigacao();
        return irrigacaoIds.ToDictionary(
            irrigacaoId => irrigacaoId,
            irrigacaoId =>
                recebidos?.GetValueOrDefault(irrigacaoId) ?? ConsultaConsolidadoSetores.Indisponivel
        );
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Setores indisponível: não foi possível verificar os vínculos da irrigação {IrrigacaoId}."
    )]
    private static partial void LogVinculosNaoVerificados(ILogger logger, Guid irrigacaoId);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Setores indisponível: consolidado dos setores da irrigação {IrrigacaoId} não obtido."
    )]
    private static partial void LogConsolidadoIndisponivel(ILogger logger, Guid irrigacaoId);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Setores indisponível: consolidado dos setores não obtido para {Indisponiveis} de {Solicitadas} irrigações."
    )]
    private static partial void LogConsolidadosIndisponiveis(
        ILogger logger,
        int indisponiveis,
        int solicitadas
    );
}
