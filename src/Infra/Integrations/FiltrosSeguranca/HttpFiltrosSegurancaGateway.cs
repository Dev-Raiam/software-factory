namespace Irrigacao.Api.Infra.Integrations.FiltrosSeguranca;

internal sealed partial class HttpFiltrosSegurancaGateway(
    HttpClient httpClient,
    ILogger<HttpFiltrosSegurancaGateway> logger
) : IFiltrosSegurancaGateway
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
        Message = "Filtros de segurança indisponível: não foi possível verificar os vínculos da irrigação {IrrigacaoId}."
    )]
    private static partial void LogVinculosNaoVerificados(ILogger logger, Guid irrigacaoId);
}
