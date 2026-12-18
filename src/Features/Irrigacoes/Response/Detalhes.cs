namespace Irrigacao.Api.Features.Irrigacoes.Response;

public sealed record Detalhes(
    Guid Id,
    string Identificacao,
    string EstadoCadastral,
    string SituacaoAutomacao,
    Acoes Acoes
);
