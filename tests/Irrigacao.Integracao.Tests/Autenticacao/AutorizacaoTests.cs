using System.Net;
using Irrigacao.Api.Infra.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Integracao.Tests.Autenticacao;

public sealed class AutorizacaoTests(ExemploApiFactory factory) : IClassFixture<ExemploApiFactory>
{
    private const string Rota = "/v1/exemplos";

    [Fact]
    public async Task Sem_token_responde_401()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(Rota);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Token_assinado_com_outra_chave_responde_401()
    {
        using var response = await GetCom(
            Tokens.EmitirComOutraChave(
                true,
                Guid.NewGuid().ToString(),
                Funcionalidades.GerenciarIrrigacoes
            )
        );

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    [InlineData("false")]
    public async Task Token_sem_email_verificado_responde_403(object? emailVerificado)
    {
        using var response = await GetCom(
            Tokens.Emitir(
                emailVerificado,
                Guid.NewGuid().ToString(),
                Funcionalidades.GerenciarIrrigacoes
            )
        );

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Token_verificado_sem_a_funcionalidade_responde_403()
    {
        using var response = await GetCom(
            Tokens.Verificado(Guid.NewGuid(), Funcionalidades.AdicionarIrrigacao)
        );

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Token_verificado_com_a_funcionalidade_entre_varias_responde_200()
    {
        using var response = await GetCom(
            Tokens.Verificado(
                Guid.NewGuid(),
                Funcionalidades.AdicionarIrrigacao,
                Funcionalidades.GerenciarIrrigacoes
            )
        );

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Cada_funcionalidade_tem_uma_politica()
    {
        var provider = factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();

        foreach (var funcionalidade in Funcionalidades.All)
        {
            Assert.NotNull(await provider.GetPolicyAsync(funcionalidade));
        }

        Assert.Equal(7, Funcionalidades.All.Distinct().Count());
    }

    private async Task<HttpResponseMessage> GetCom(string token)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = Tokens.Bearer(token);
        return await client.GetAsync(Rota);
    }
}
