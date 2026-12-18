using System.Text.Json.Nodes;
using Irrigacao.Api.Infra.Outbox;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;
using AgregadoIrrigacao = Irrigacao.Api.Domain.Entities.Irrigacao.Irrigacao;

namespace Irrigacao.Integracao.Tests.Irrigacoes;

public static class IrrigacoesNoBanco
{
    public static async Task<List<AgregadoIrrigacao>> DaConta(BancoMigrado banco, Guid conta)
    {
        await using var contexto = banco.CriarContextoDaConta(conta);
        return await contexto.Set<AgregadoIrrigacao>().AsNoTracking().ToListAsync();
    }

    public static async Task<int> MensagensNoOutbox(BancoMigrado banco)
    {
        await using var contexto = banco.CriarContextoDoServico();
        return await contexto.Set<OutboxMessage>().CountAsync();
    }

    public static async Task<List<(string Tipo, JsonNode Payload)>> EventosDaIrrigacao(
        BancoMigrado banco,
        Guid irrigacaoId
    )
    {
        await using var contexto = banco.CriarContextoDoServico();
        var mensagens = await contexto
            .Set<OutboxMessage>()
            .AsNoTracking()
            .Where(mensagem => mensagem.Payload.Contains(irrigacaoId.ToString()))
            .ToListAsync();
        return mensagens
            .Select(mensagem => (mensagem.Type, JsonNode.Parse(mensagem.Payload)!))
            .ToList();
    }
}
