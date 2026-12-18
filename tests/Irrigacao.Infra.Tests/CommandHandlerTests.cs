using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Events;
using Irrigacao.Api.Infra.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Irrigacao.Infra.Tests;

public sealed class CommandHandlerTests
{
    [Fact]
    public async Task Commit_envia_os_eventos_adicionados_e_depois_limpa_a_lista()
    {
        var unidade = new UnidadeDeTrabalhoQueRegistra();
        var handler = new HandlerDeTeste();
        var evento = new EventoDeTeste();

        handler.AddEvent(evento);
        await handler.Confirmar(unidade);
        await handler.Confirmar(unidade);

        Assert.Equal(
            [
                [evento],
                [],
            ],
            unidade.Commits
        );
    }

    [Fact]
    public async Task Commit_que_falha_mantem_os_eventos_pendentes()
    {
        var unidade = new UnidadeDeTrabalhoQueRegistra { FalhasRestantes = 1 };
        var handler = new HandlerDeTeste();
        var evento = new EventoDeTeste();

        handler.AddEvent(evento);
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Confirmar(unidade));
        await handler.Confirmar(unidade);

        Assert.Equal(
            [
                [evento],
                [evento],
            ],
            unidade.Commits
        );
    }

    private sealed class HandlerDeTeste : CommandHandler
    {
        public Task Confirmar(IUnitOfWork<DbContext> unidade) =>
            Commit(unidade, CancellationToken.None);
    }

    private sealed class EventoDeTeste() : IntegrationEvent(DateTimeOffset.UnixEpoch)
    {
        protected override string DeclaredContractName => "EVT_TESTE";
    }

    private sealed class UnidadeDeTrabalhoQueRegistra : IUnitOfWork<DbContext>
    {
        public int FalhasRestantes { get; set; }

        public List<IntegrationEvent[]> Commits { get; } = [];

        public DbContext Context => throw new NotSupportedException();

        public Task Commit(
            IEnumerable<IntegrationEvent> events,
            CancellationToken cancellationToken
        )
        {
            Commits.Add([.. events]);
            if (FalhasRestantes > 0)
            {
                FalhasRestantes--;
                throw new InvalidOperationException("Falha simulada.");
            }

            return Task.CompletedTask;
        }
    }
}
