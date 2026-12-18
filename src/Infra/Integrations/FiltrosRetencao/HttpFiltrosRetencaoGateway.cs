namespace Irrigacao.Api.Infra.Integrations.FiltrosRetencao;

internal sealed partial class HttpFiltrosRetencaoGateway(
    HttpClient httpClient,
    ILogger<HttpFiltrosRetencaoGateway> logger
) : IFiltrosRetencaoGateway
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

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Filtros de retenção indisponível: não foi possível verificar os vínculos da irrigação {IrrigacaoId}."
    )]
    private static partial void LogVinculosNaoVerificados(ILogger logger, Guid irrigacaoId);
}
