using Irrigacao.Api.Infra.Data;
using Irrigacao.Api.Infra.Tenancy;

namespace Irrigacao.Api.Domain.Entities.Irrigacao;

public sealed class Irrigacao : IAggregateRoot, ITenant
{
    public const string JaArquivadaMessage = "A irrigação já está arquivada.";
    public const string JaAtivaMessage = "A irrigação já está ativa.";

    private Irrigacao()
    {
        Identificacao = null!;
        ChaveComparacao = null!;
    }

    private Irrigacao(Identificacao identificacao, DateTimeOffset agora)
    {
        IdPublico = Guid.NewGuid();
        Identificacao = identificacao;
        ChaveComparacao = identificacao.ChaveComparacao;
        EstadoCadastral = EstadoCadastral.Ativa;
        UltimaMovimentacao = agora.ToUniversalTime();
    }

    public int Id { get; private set; }

    public Guid IdPublico { get; private set; }

    public Guid ContaId { get; private set; }

    public Identificacao Identificacao { get; private set; }

    public string ChaveComparacao { get; private set; }

    public EstadoCadastral EstadoCadastral { get; private set; }

    public DateTimeOffset UltimaMovimentacao { get; private set; }

    public static Irrigacao Criar(Identificacao identificacao, DateTimeOffset agora) =>
        new(identificacao, agora);

    public void AlterarIdentificacao(Identificacao identificacao, DateTimeOffset agora)
    {
        Identificacao = identificacao;
        ChaveComparacao = identificacao.ChaveComparacao;
        UltimaMovimentacao = agora.ToUniversalTime();
    }

    public void Arquivar(DateTimeOffset agora)
    {
        if (EstadoCadastral == EstadoCadastral.Arquivada)
        {
            throw new InvalidOperationException(JaArquivadaMessage);
        }

        EstadoCadastral = EstadoCadastral.Arquivada;
        UltimaMovimentacao = agora.ToUniversalTime();
    }

    public void Restaurar(DateTimeOffset agora)
    {
        if (EstadoCadastral == EstadoCadastral.Ativa)
        {
            throw new InvalidOperationException(JaAtivaMessage);
        }

        EstadoCadastral = EstadoCadastral.Ativa;
        UltimaMovimentacao = agora.ToUniversalTime();
    }
}
