using Irrigacao.Api.Infra.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Irrigacao.Infra.Tests;

public sealed class RequestHandlerTests
{
    [Fact]
    public void Sem_erros_adicionados_nao_ha_erros()
    {
        Assert.False(new HandlerDeTeste().HasErrors);
    }

    [Fact]
    public void Add_error_converte_a_chave_para_camel_case()
    {
        var handler = new HandlerDeTeste();

        handler.AddError("Nome", "O nome é obrigatório.");
        handler.AddError("Endereco.Rua", "A rua é obrigatória.");

        Assert.True(handler.HasErrors);
        var problem = Assert.IsType<ValidationProblemDetails>(handler.BadRequestFromErrors().Value);
        Assert.Equal(400, handler.BadRequestFromErrors().StatusCode);
        Assert.Equal(["endereco.rua", "nome"], problem.Errors.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(["O nome é obrigatório."], problem.Errors["nome"]);
    }

    [Fact]
    public void Erros_no_mesmo_campo_sao_agrupados()
    {
        var handler = new QueryHandlerDeTeste();

        handler.AddError("Nome", "Primeira.");
        handler.AddError("nome", "Segunda.");

        var problem = Assert.IsType<ValidationProblemDetails>(handler.BadRequestFromErrors().Value);
        Assert.Equal(["Primeira.", "Segunda."], problem.Errors["nome"]);
    }

    private sealed class HandlerDeTeste : CommandHandler;

    private sealed class QueryHandlerDeTeste : QueryHandler;
}
