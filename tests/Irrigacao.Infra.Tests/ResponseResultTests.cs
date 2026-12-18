using System.Text.Json;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Api.Infra.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Irrigacao.Infra.Tests;

public sealed class ResponseResultTests
{
    private const string ProblemJson = "application/problem+json";

    private static readonly IServiceProvider Services = new ServiceCollection()
        .AddLogging()
        .AddControllers()
        .AddServiceJsonOptions()
        .Services.BuildServiceProvider();

    [Fact]
    public async Task Ok_responde_200_com_o_corpo_em_json()
    {
        var response = await Execute(ResponseResult.Ok(new { Nome = "Valor" }));

        Assert.Equal(200, response.Status);
        Assert.Equal("application/json", response.MediaType);
        Assert.Equal("Valor", response.Body!.RootElement.GetProperty("nome").GetString());
    }

    [Fact]
    public async Task Created_responde_201_com_location_e_corpo()
    {
        var response = await Execute(ResponseResult.Created("/v1/itens/42", new { Id = 42 }));

        Assert.Equal(201, response.Status);
        Assert.Equal("/v1/itens/42", response.Location);
        Assert.Equal(42, response.Body!.RootElement.GetProperty("id").GetInt32());
    }

    [Fact]
    public async Task No_content_responde_204_sem_corpo()
    {
        var response = await Execute(ResponseResult.NoContent());

        Assert.Equal(204, response.Status);
        Assert.Null(response.Body);
    }

    [Fact]
    public async Task Bad_request_responde_400_validation_problem_com_chaves_em_camel_case()
    {
        var response = await Execute(
            ResponseResult.BadRequest([
                KeyValuePair.Create("Nome", new[] { "O nome é obrigatório." }),
                KeyValuePair.Create("Endereco.Rua", new[] { "A rua é obrigatória." }),
            ])
        );

        Assert.Equal(400, response.Status);
        Assert.Equal(ProblemJson, response.MediaType);
        var root = response.Body!.RootElement;
        Assert.Equal(400, root.GetProperty("status").GetInt32());
        Assert.Equal(ResponseResult.BadRequestTitle, root.GetProperty("title").GetString());
        var errors = root.GetProperty("errors");
        Assert.Equal(
            "O nome é obrigatório.",
            errors.GetProperty("nome").EnumerateArray().Single().GetString()
        );
        Assert.True(errors.TryGetProperty("endereco.rua", out _));
        Assert.False(errors.TryGetProperty("Nome", out _));
    }

    [Fact]
    public async Task Not_found_responde_404_problem_details_com_a_mensagem()
    {
        var response = await Execute(ResponseResult.NotFound("Item não encontrado."));

        AssertProblem(response, 404, "Item não encontrado.");
    }

    [Fact]
    public async Task Conflict_responde_409_problem_details_com_a_mensagem()
    {
        var response = await Execute(ResponseResult.Conflict("Item já existe."));

        AssertProblem(response, 409, "Item já existe.");
    }

    [Theory]
    [InlineData("Nome", "nome")]
    [InlineData("Endereco.Rua", "endereco.rua")]
    [InlineData("Itens[0].Nome", "itens[0].nome")]
    [InlineData("nome", "nome")]
    [InlineData("", "")]
    public void Nome_do_campo_e_convertido_para_camel_case(string campo, string esperado)
    {
        Assert.Equal(esperado, ResponseResult.CamelCaseFieldName(campo));
    }

    private static void AssertProblem(ExecutedResponse response, int status, string detail)
    {
        Assert.Equal(status, response.Status);
        Assert.Equal(ProblemJson, response.MediaType);
        var root = response.Body!.RootElement;
        Assert.Equal(status, root.GetProperty("status").GetInt32());
        Assert.Equal(detail, root.GetProperty("detail").GetString());
    }

    private static async Task<ExecutedResponse> Execute(ResponseResult result)
    {
        using var scope = Services.CreateScope();
        var httpContext = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        using var body = new MemoryStream();
        httpContext.Response.Body = body;

        await result
            .ToActionResult()
            .ExecuteResultAsync(
                new ActionContext(httpContext, new RouteData(), new ActionDescriptor())
            );

        var text = System.Text.Encoding.UTF8.GetString(body.ToArray());
        return new ExecutedResponse(
            httpContext.Response.StatusCode,
            httpContext.Response.ContentType?.Split(';')[0],
            httpContext.Response.Headers.Location.ToString() is { Length: > 0 } location
                ? location
                : null,
            text.Length > 0 ? JsonDocument.Parse(text) : null
        );
    }

    private sealed record ExecutedResponse(
        int Status,
        string? MediaType,
        string? Location,
        JsonDocument? Body
    );
}
