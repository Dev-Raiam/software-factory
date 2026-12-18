namespace Irrigacao.Api.Infra.Integrations;

internal sealed class VinculosResponse
{
    public bool? PossuiVinculos { get; init; }

    public VerificacaoVinculos ToVerificacao() =>
        PossuiVinculos switch
        {
            true => VerificacaoVinculos.ComVinculos,
            false => VerificacaoVinculos.SemVinculos,
            null => VerificacaoVinculos.NaoVerificado,
        };
}
