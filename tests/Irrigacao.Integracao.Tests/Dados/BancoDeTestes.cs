using Irrigacao.Api.Infra.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Irrigacao.Integracao.Tests.Dados;

public class BancoDeTestes : IAsyncLifetime
{
    public const string VariavelDoServidor = "IRRIGACAO_TESTS_SQLSERVER";
    public const string ServidorPadrao =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true";

    private bool criado;

    public static string Servidor =>
        Environment.GetEnvironmentVariable(VariavelDoServidor) is { Length: > 0 } servidor
            ? servidor
            : ServidorPadrao;

    public string ConnectionString { get; } = ComBanco($"IrrigacaoTestes_{Guid.NewGuid():N}");

    public static string ComBanco(string nome) =>
        new SqlConnectionStringBuilder(Servidor) { InitialCatalog = nome }.ConnectionString;

    public async Task InitializeAsync()
    {
        await VerificarServidor();
        criado = true;
        await CriarEsquema();
    }

    public async Task DisposeAsync()
    {
        if (!criado)
        {
            return;
        }

        await using var contexto = CriarContexto(contaId: null);
        await contexto.Database.EnsureDeletedAsync();
    }

    public ContextoDeTeste CriarContexto(Guid? contaId) =>
        new(
            new DbContextOptionsBuilder<ContextoDeTeste>().UseSqlServer(ConnectionString).Options,
            new ContaFixa(contaId)
        );

    public ContextoDeTeste CriarContextoComLog(Guid? contaId, ILoggerFactory loggerFactory) =>
        new(
            new DbContextOptionsBuilder<ContextoDeTeste>()
                .UseSqlServer(ConnectionString)
                .UseLoggerFactory(loggerFactory)
                .Options,
            new ContaFixa(contaId)
        );

    public IrrigacaoDbContext CriarContextoDoServico() =>
        new(
            new DbContextOptionsBuilder<IrrigacaoDbContext>()
                .UseSqlServer(ConnectionString)
                .Options,
            new ContaFixa(null)
        );

    protected virtual async Task CriarEsquema()
    {
        await using var contexto = CriarContexto(contaId: null);
        await contexto.Database.EnsureCreatedAsync();
    }

    private static async Task VerificarServidor()
    {
        try
        {
            await using var conexao = new SqlConnection(ComBanco("master"));
            await conexao.OpenAsync();
        }
        catch (SqlException excecao)
        {
            throw new InvalidOperationException(
                $"Não foi possível conectar ao SQL Server dos testes de integração. Os testes de banco não são ignorados: instale o SQL Server LocalDB (MSSQLLocalDB) ou defina a variável de ambiente {VariavelDoServidor} com a connection string de um servidor acessível.",
                excecao
            );
        }
    }
}
