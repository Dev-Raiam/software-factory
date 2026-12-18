using System.Net;
using System.Text.Json;
using Irrigacao.Api.Infra.Errors;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Integracao.Tests.Autenticacao;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Irrigacao.Integracao.Tests;

public sealed class SqlServerExceptionHandlerTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>
{
    private const string IndiceUnicoRoute = "/teste/indice-unico";
    private const string ChavePrimariaRoute = "/teste/chave-primaria";
    private const string RemoverPaiRoute = "/teste/remover-pai";
    private const string IncluirFilhoSemPaiRoute = "/teste/incluir-filho-sem-pai";
    private const string ValorDuplicado = "valor-duplicado-sensivel-7c1e";
    private const string TextoDoValorDuplicado = "duplicate key value";

    private readonly LogsCapturados logs = new();

    private static readonly string[] DetalhesInternos =
    [
        "SqlException",
        "DbUpdateException",
        ContextoDeTeste.IndiceUnicoDoNome,
        ContextoDeTeste.ChaveEstrangeiraDoPai,
        "PK_Pais",
        "RegistrosDeAmostra",
        "Filhos",
        "dbo.",
    ];

    [Theory]
    [InlineData(IndiceUnicoRoute)]
    [InlineData(ChavePrimariaRoute)]
    public async Task Violacao_de_chave_unica_responde_409_sem_detalhe_do_banco(string route)
    {
        var (response, body) = await Get(route);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        using var problem = JsonDocument.Parse(body);
        Assert.Equal(409, problem.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(
            SqlServerExceptionHandler.DuplicateMessage,
            problem.RootElement.GetProperty("detail").GetString()
        );
        AssertSemDetalheInterno(body);
    }

    [Theory]
    [InlineData(IndiceUnicoRoute, 2601, ContextoDeTeste.IndiceUnicoDoNome)]
    [InlineData(ChavePrimariaRoute, 2627, "PK_Pais")]
    public async Task Violacao_de_chave_unica_registra_codigo_e_restricao_sem_os_valores(
        string route,
        int codigo,
        string restricao
    )
    {
        await Get(route);

        var registro = Assert.Single(
            logs.Todos,
            log => log.Categoria == typeof(SqlServerExceptionHandler).FullName
        );
        Assert.Equal(LogLevel.Warning, registro.Nivel);
        Assert.Contains(codigo.ToString(), registro.Texto);
        Assert.Contains(restricao, registro.Texto);
        Assert.All(
            logs.Todos,
            log =>
            {
                Assert.DoesNotContain(ValorDuplicado, log.Texto);
                Assert.DoesNotContain(TextoDoValorDuplicado, log.Texto);
            }
        );
    }

    [Fact]
    public async Task Remocao_de_registro_em_uso_responde_400_com_orientacao_de_arquivar()
    {
        var (response, body) = await Get(RemoverPaiRoute);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        using var problem = JsonDocument.Parse(body);
        Assert.Equal(400, problem.RootElement.GetProperty("status").GetInt32());
        var mensagens = problem.RootElement.GetProperty("errors").GetProperty("id");
        Assert.Equal(
            [SqlServerExceptionHandler.InUseMessage],
            mensagens.EnumerateArray().Select(mensagem => mensagem.GetString())
        );
        AssertSemDetalheInterno(body);
    }

    [Fact]
    public async Task Chave_estrangeira_violada_na_inclusao_continua_500()
    {
        var (response, body) = await Get(IncluirFilhoSemPaiRoute);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(
            ResponseResult.ProblemJsonMediaType,
            response.Content.Headers.ContentType?.MediaType
        );
        AssertSemDetalheInterno(body);
    }

    private async Task<(HttpResponseMessage Response, string Body)> Get(string route)
    {
        await using var factory = new ApiFactory().WithWebHostBuilder(builder =>
            builder
                .ConfigureLogging(logging => logging.AddProvider(logs))
                .ConfigureServices(services =>
                    services.AddSingleton<IStartupFilter>(new RotasQueFalhamNoBanco(banco))
                )
        );
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(
            Tokens.Verificado(Guid.NewGuid())
        );

        var response = await client.GetAsync(route);
        return (response, await response.Content.ReadAsStringAsync());
    }

    private static void AssertSemDetalheInterno(string body)
    {
        foreach (var detalhe in DetalhesInternos)
        {
            Assert.DoesNotContain(detalhe, body);
        }
    }

    private sealed class RotasQueFalhamNoBanco(BancoDeTestes banco) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) =>
            app =>
            {
                next(app);
                app.Map(IndiceUnicoRoute, rota => rota.Run(IncluirNomeRepetido));
                app.Map(ChavePrimariaRoute, rota => rota.Run(IncluirPaiRepetido));
                app.Map(RemoverPaiRoute, rota => rota.Run(RemoverPaiComFilho));
                app.Map(IncluirFilhoSemPaiRoute, rota => rota.Run(IncluirFilhoSemPai));
            };

        private async Task IncluirNomeRepetido(HttpContext context)
        {
            await using var contexto = banco.CriarContextoComLog(Guid.NewGuid(), Logs(context));
            contexto.Add(RegistroDeAmostra.Criar(ValorDuplicado));
            await contexto.SaveChangesAsync();
            contexto.Add(RegistroDeAmostra.Criar(ValorDuplicado));
            await contexto.SaveChangesAsync();
        }

        private async Task IncluirPaiRepetido(HttpContext context)
        {
            var id = Guid.NewGuid();
            await using var contexto = banco.CriarContextoComLog(contaId: null, Logs(context));
            contexto.Add(Pai.Criar(id));
            await contexto.SaveChangesAsync();
            contexto.ChangeTracker.Clear();
            contexto.Add(Pai.Criar(id));
            await contexto.SaveChangesAsync();
        }

        private static ILoggerFactory Logs(HttpContext context) =>
            context.RequestServices.GetRequiredService<ILoggerFactory>();

        private async Task RemoverPaiComFilho(HttpContext context)
        {
            var id = Guid.NewGuid();
            await IncluirPai(id);
            await using (var inclusao = banco.CriarContexto(contaId: null))
            {
                inclusao.Add(Filho.Criar(id));
                await inclusao.SaveChangesAsync();
            }

            await using var remocao = banco.CriarContexto(contaId: null);
            remocao.Remove(Pai.Criar(id));
            await remocao.SaveChangesAsync();
        }

        private async Task IncluirFilhoSemPai(HttpContext context)
        {
            await using var contexto = banco.CriarContexto(contaId: null);
            contexto.Add(Filho.Criar(Guid.NewGuid()));
            await contexto.SaveChangesAsync();
        }

        private async Task IncluirPai(Guid id)
        {
            await using var contexto = banco.CriarContexto(contaId: null);
            contexto.Add(Pai.Criar(id));
            await contexto.SaveChangesAsync();
        }
    }
}
