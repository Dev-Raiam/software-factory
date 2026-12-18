namespace Irrigacao.Api.Infra.Integrations;

internal static class VinculosHttpClientExtensions
{
    public static async Task<VerificacaoVinculos> VerificarVinculosAsync(
        this HttpClient httpClient,
        Guid contaId,
        Guid irrigacaoId,
        CancellationToken cancellationToken
    )
    {
        var response = await httpClient.SendForJsonAsync<VinculosResponse>(
            HttpMethod.Get,
            $"v1/contas/{contaId}/irrigacoes/{irrigacaoId}/vinculos",
            null,
            cancellationToken
        );

        return response?.ToVerificacao() ?? VerificacaoVinculos.NaoVerificado;
    }
}
