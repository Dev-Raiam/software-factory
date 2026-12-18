using System.Text.Json;
using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Outbox;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests;

public sealed class UnitOfWorkTests(BancoDeTestes banco) : IClassFixture<BancoDeTestes>
{
    private static readonly DateTimeOffset Momento = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly Guid conta = Guid.NewGuid();

    [Fact]
    public async Task Evento_com_id_repetido_no_outbox_desfaz_o_registro_e_nao_grava_segundo_evento()
    {
        var primeiro = RegistroDeAmostra.Criar(NomeUnico());
        var eventoGravado = AmostraCriada.De(primeiro, Momento);
        await Confirmar(primeiro, eventoGravado);

        var segundo = RegistroDeAmostra.Criar(NomeUnico());
        var eventoRepetido = new AmostraCriada(Momento)
        {
            Id = eventoGravado.Id,
            AmostraId = segundo.Id,
            RegistradaEm = Momento,
            Vazao = 1m,
            Situacao = SituacaoDaAmostra.Ativa,
            Detalhe = new DetalheDaAmostra(segundo.Nome, 2),
        };

        await Assert.ThrowsAsync<DbUpdateException>(() => Confirmar(segundo, eventoRepetido));

        await using var leitura = banco.CriarContexto(conta);
        Assert.False(await leitura.Set<RegistroDeAmostra>().AnyAsync(r => r.Id == segundo.Id));
        Assert.Equal(
            1,
            await leitura.Set<OutboxMessage>().CountAsync(m => m.Id == eventoGravado.Id)
        );
        var gravado = await leitura.Set<OutboxMessage>().SingleAsync(m => m.Id == eventoGravado.Id);
        Assert.Contains(primeiro.Id.ToString(), gravado.Payload);
    }

    [Fact]
    public async Task Registro_que_viola_indice_unico_nao_grava_o_evento()
    {
        var nome = NomeUnico();
        var original = RegistroDeAmostra.Criar(nome);
        await Confirmar(original, AmostraCriada.De(original, Momento));

        var duplicado = RegistroDeAmostra.Criar(nome);
        var evento = AmostraCriada.De(duplicado, Momento);

        await Assert.ThrowsAsync<DbUpdateException>(() => Confirmar(duplicado, evento));

        await using var leitura = banco.CriarContexto(conta);
        Assert.False(await leitura.Set<OutboxMessage>().AnyAsync(m => m.Id == evento.Id));
        Assert.False(await leitura.Set<RegistroDeAmostra>().AnyAsync(r => r.Id == duplicado.Id));
    }

    [Fact]
    public async Task Handler_que_adiciona_evento_grava_registro_e_evento_pendente_no_commit()
    {
        var nome = NomeUnico();
        await using (var contexto = banco.CriarContexto(conta))
        {
            var handler = new RegistrarAmostra.Handler(
                new UnitOfWork<ContextoDeTeste>(contexto),
                new RelogioControlavel(Momento)
            );

            await handler.Handle(new RegistrarAmostra { Nome = nome }, CancellationToken.None);
        }

        await using var leitura = banco.CriarContexto(conta);
        var registro = await leitura.Set<RegistroDeAmostra>().SingleAsync(r => r.Nome == nome);
        var mensagem = await leitura
            .Set<OutboxMessage>()
            .SingleAsync(m => m.Payload.Contains(registro.Id.ToString()));
        Assert.Equal(AmostraCriada.NomeDoContrato, mensagem.Type);
        Assert.Null(mensagem.PublishedAt);
        Assert.Equal(0, mensagem.Attempts);
        Assert.Equal(Momento, mensagem.OccurredAt);

        using var payload = JsonDocument.Parse(mensagem.Payload);
        var raiz = payload.RootElement;
        Assert.Equal(mensagem.Id, raiz.GetProperty("id").GetGuid());
        Assert.Equal(registro.Id, raiz.GetProperty("amostraId").GetGuid());
        Assert.Equal(AmostraCriada.VazaoInicial, raiz.GetProperty("vazao").GetDecimal());
        Assert.Equal(nome, raiz.GetProperty("detalhe").GetProperty("nome").GetString());
        Assert.False(raiz.TryGetProperty("contractName", out _));
    }

    private async Task Confirmar(RegistroDeAmostra registro, AmostraCriada evento)
    {
        await using var contexto = banco.CriarContexto(conta);
        contexto.Set<RegistroDeAmostra>().Add(registro);
        await new UnitOfWork<ContextoDeTeste>(contexto).Commit([evento], CancellationToken.None);
    }

    private static string NomeUnico() => $"Amostra {Guid.NewGuid():N}";
}
