using System.Net;
using System.Text.Json;
using Irrigacao.Api.Infra.Errors;
using Irrigacao.Api.Infra.Results;
using Irrigacao.Integracao.Tests.Dados;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests;

public sealed class SqlServerExceptionHandlerTests(BancoDeTestes banco)
    : IClassFixture<BancoDeTestes>
{
    private const string IndiceUnicoRoute = "/teste/indice-unico";
    private const string ChavePrimariaRoute = "/teste/chave-primaria";
    private const string RemoverPaiRoute = "/teste/remover-pai";
    private const string IncluirFilhoSemPaiRoute = "/teste/incluir-filho-sem-pai";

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
            builder.ConfigureServices(services =>
                services.AddSingleton<IStartupFilter>(new RotasQueFalhamNoBanco(banco))
            )
        );
        using var client = factory.CreateClient();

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
            var conta = Guid.NewGuid();
            await using var contexto = banco.CriarContexto(conta);
            contexto.Add(RegistroDeAmostra.Criar("Repetido"));
            await contexto.SaveChangesAsync();
            contexto.Add(RegistroDeAmostra.Criar("Repetido"));
            await contexto.SaveChangesAsync();
        }

        private async Task IncluirPaiRepetido(HttpContext context)
        {
            var id = Guid.NewGuid();
            await IncluirPai(id);
            await IncluirPai(id);
        }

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
