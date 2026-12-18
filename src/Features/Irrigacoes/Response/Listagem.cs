namespace Irrigacao.Api.Features.Irrigacoes.Response;

public sealed record Listagem(
    Guid Id,
    string Identificacao,
    string EstadoCadastral,
    DateTimeOffset UltimaMovimentacao
);
