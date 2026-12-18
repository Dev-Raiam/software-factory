namespace Irrigacao.Api.Features.Irrigacoes.Response;

public sealed record Acoes(Acao AlterarIdentificacao, Acao Remover, Acao Arquivar, Acao Restaurar);
