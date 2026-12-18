namespace Irrigacao.Api.Infra.Integrations.Automacao;

internal sealed partial class HttpAutomacaoGateway(
    HttpClient httpClient,
    ILogger<HttpAutomacaoGateway> logger
) : IAutomacaoGateway
{
    public async Task<ConsultaSituacaoAutomacao> ObterSituacaoAsync(
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    )
    {
        var response = await httpClient.SendForJsonAsync<SituacaoAutomacaoResponse>(
            HttpMethod.Get,
            $"v1/contas/{contaId}/irrigacoes/{irrigacaoId}/situacao-automacao",
            null,
            cancellationToken
        );

        var consulta = response?.ToConsulta() ?? ConsultaSituacaoAutomacao.Indisponivel;
        if (!consulta.Disponivel)
        {
            LogSituacaoIndisponivel(logger, irrigacaoId);
        }

        return consulta;
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Automação indisponível: situação da integração da irrigação {IrrigacaoId} não obtida."
    )]
    private static partial void LogSituacaoIndisponivel(ILogger logger, Guid irrigacaoId);
}
