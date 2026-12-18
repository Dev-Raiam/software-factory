using Irrigacao.Api.Infra.Events;

namespace Irrigacao.Integracao.Tests.Dados;

public sealed class AmostraCriada(DateTimeOffset occurredAt) : IntegrationEvent(occurredAt)
{
    public const string NomeDoContrato = "EVT_IRR_AMOSTRA_CRIACAO";
    public const decimal VazaoInicial = 12.5m;

    protected override string DeclaredContractName => NomeDoContrato;

    public required Guid AmostraId { get; init; }

    public required DateTimeOffset RegistradaEm { get; init; }

    public required decimal Vazao { get; init; }

    public required SituacaoDaAmostra Situacao { get; init; }

    public required DetalheDaAmostra Detalhe { get; init; }

    public static AmostraCriada De(RegistroDeAmostra registro, DateTimeOffset momento) =>
        new(momento)
        {
            AmostraId = registro.Id,
            RegistradaEm = momento,
            Vazao = VazaoInicial,
            Situacao = SituacaoDaAmostra.Ativa,
            Detalhe = new DetalheDaAmostra(registro.Nome, 1),
        };
}
