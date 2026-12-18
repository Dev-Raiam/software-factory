using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Outbox;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Integracao.Tests;

public sealed class OutboxPublisherTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>,
        IAsyncLifetime
{
    private static readonly DateTimeOffset Inicio = new(2026, 3, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly RelogioControlavel relogio = new(Inicio);
    private readonly TransporteDeTeste transporte = new();

    public async Task InitializeAsync()
    {
        await using var contexto = banco.CriarContexto(contaId: null);
        await contexto.Set<OutboxMessage>().ExecuteDeleteAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Evento_confirmado_e_entregue_uma_unica_vez_em_dois_lotes()
    {
        var evento = await ConfirmarEvento();

        await PublicarLote(transporte);
        await PublicarLote(transporte);

        var recebido = Assert.Single(transporte.Recebidos);
        Assert.Equal(evento.Id, recebido.Id);
        Assert.Equal(AmostraCriada.NomeDoContrato, recebido.Contrato);
        var mensagem = await Mensagem(evento.Id);
        Assert.Equal(recebido.Payload, mensagem.Payload);
        Assert.Equal(Inicio, mensagem.PublishedAt);
    }

    [Fact]
    public async Task Evento_de_transacao_desfeita_nunca_e_entregue()
    {
        var evento = NovoEvento();
        await using (var contexto = banco.CriarContexto(Guid.NewGuid()))
        {
            await using var transacao = await contexto.Database.BeginTransactionAsync();
            await new UnitOfWork<ContextoDeTeste>(contexto).Commit(
                [evento],
                CancellationToken.None
            );
            await transacao.RollbackAsync();
        }

        await PublicarLote(transporte);
        await PublicarLote(transporte);

        Assert.Equal(0, transporte.Chamadas);
        await using var leitura = banco.CriarContexto(contaId: null);
        Assert.False(await leitura.Set<OutboxMessage>().AnyAsync(m => m.Id == evento.Id));
    }

    [Fact]
    public async Task Falha_do_transporte_mantem_o_evento_pendente_e_agenda_nova_tentativa_apos_o_atraso_base()
    {
        var evento = await ConfirmarEvento();
        transporte.FalhasRestantes = 1;

        await PublicarLote(transporte);

        var aposFalha = await Mensagem(evento.Id);
        Assert.Equal(1, aposFalha.Attempts);
        Assert.Null(aposFalha.PublishedAt);
        Assert.Equal(Inicio + OutboxPublisher.BaseRetryDelay, aposFalha.NextAttemptAt);
        Assert.Contains("Falha simulada do transporte.", aposFalha.LastError);

        relogio.Avancar(OutboxPublisher.BaseRetryDelay - TimeSpan.FromSeconds(1));
        await PublicarLote(transporte);

        Assert.Equal(1, transporte.Chamadas);
        Assert.Null((await Mensagem(evento.Id)).PublishedAt);

        relogio.Avancar(TimeSpan.FromSeconds(1));
        await PublicarLote(transporte);

        Assert.Equal(evento.Id, Assert.Single(transporte.Recebidos).Id);
        Assert.Equal(relogio.GetUtcNow(), (await Mensagem(evento.Id)).PublishedAt);
    }

    [Fact]
    public async Task Segunda_falha_seguida_dobra_o_atraso()
    {
        var evento = await ConfirmarEvento();
        transporte.FalhasRestantes = 2;

        await PublicarLote(transporte);
        relogio.Avancar(OutboxPublisher.BaseRetryDelay);
        await PublicarLote(transporte);

        var mensagem = await Mensagem(evento.Id);
        Assert.Equal(2, mensagem.Attempts);
        Assert.Null(mensagem.PublishedAt);
        Assert.Equal(
            relogio.GetUtcNow() + (OutboxPublisher.BaseRetryDelay * 2),
            mensagem.NextAttemptAt
        );
    }

    [Theory]
    [InlineData(1, 5)]
    [InlineData(2, 10)]
    [InlineData(3, 20)]
    [InlineData(7, 300)]
    [InlineData(100, 300)]
    public void Atraso_dobra_a_cada_tentativa_ate_o_limite(int tentativas, int segundos)
    {
        Assert.Equal(TimeSpan.FromSeconds(segundos), OutboxPublisher.RetryDelay(tentativas));
    }

    [Fact]
    public async Task Transporte_de_log_registra_o_id_e_o_contrato_sem_o_payload()
    {
        var evento = await ConfirmarEvento();
        var logger = new LoggerQueCaptura<LogOutboxTransport>();

        await PublicarLote(new LogOutboxTransport(logger));

        var mensagem = Assert.Single(logger.Mensagens);
        Assert.Contains(evento.Id.ToString(), mensagem);
        Assert.Contains(AmostraCriada.NomeDoContrato, mensagem);
        Assert.DoesNotContain(evento.Detalhe.Nome, mensagem);
        Assert.DoesNotContain(evento.AmostraId.ToString(), mensagem);
        Assert.NotNull((await Mensagem(evento.Id)).PublishedAt);
    }

    private static AmostraCriada NovoEvento() =>
        AmostraCriada.De(RegistroDeAmostra.Criar($"Amostra {Guid.NewGuid():N}"), Inicio);

    private async Task<AmostraCriada> ConfirmarEvento()
    {
        var evento = NovoEvento();
        await using var contexto = banco.CriarContexto(contaId: null);
        await new UnitOfWork<ContextoDeTeste>(contexto).Commit([evento], CancellationToken.None);
        return evento;
    }

    private async Task PublicarLote(IOutboxTransport transporteDoLote)
    {
        await using var contexto = banco.CriarContexto(contaId: null);
        await new OutboxPublisher(contexto, transporteDoLote, relogio).PublishBatch(
            CancellationToken.None
        );
    }

    private async Task<OutboxMessage> Mensagem(Guid id)
    {
        await using var contexto = banco.CriarContexto(contaId: null);
        return await contexto.Set<OutboxMessage>().AsNoTracking().SingleAsync(m => m.Id == id);
    }
}
