using System.Globalization;
using System.Net;
using System.Text.Json;
using Irrigacao.Api.Infra.Integrations;
using Irrigacao.Api.Infra.Integrations.Setores;

namespace Irrigacao.Integracao.Tests.Integrations;

public sealed class SetoresGatewayTests
{
    private static readonly Guid ContaId = Guid.NewGuid();

    [Fact]
    public async Task Consolidado_de_tres_irrigacoes_faz_uma_so_requisicao_post_com_os_tres_ids()
    {
        Guid[] ids = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()];
        var handler = StubHttpMessageHandler.RespondingOk(
            Itens(Item(ids[0]), Item(ids[1]), Item(ids[2]))
        );
        using var host = new GatewayHost(handler);

        var consolidados = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadosAsync(ContaId, ids, CancellationToken.None);

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal(
            $"{GatewayHost.SetoresBaseUrl}/v1/contas/{ContaId}/irrigacoes/consolidado",
            request.Uri.ToString()
        );
        Assert.False(request.HasAuthorizationHeader);
        Assert.Equal(ids, IdsEnviados(request));
        Assert.Equal(ids.Order(), consolidados.Keys.Order());
        Assert.All(consolidados.Values, consulta => Assert.True(consulta.Disponivel));
    }

    [Fact]
    public async Task Irrigacao_ausente_do_lote_fica_indisponivel_e_as_demais_mantem_os_valores()
    {
        Guid[] ids = [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()];
        var handler = StubHttpMessageHandler.RespondingOk(
            Itens(
                Item(ids[0], setoresAtivos: 2, vazao: "10.5"),
                Item(ids[2], setoresAtivos: 4, vazao: "7")
            )
        );
        using var host = new GatewayHost(handler);

        var consolidados = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadosAsync(ContaId, ids, CancellationToken.None);

        Assert.Equal(3, consolidados.Count);
        Assert.Same(ConsultaConsolidadoSetores.Indisponivel, consolidados[ids[1]]);
        Assert.Equal(2, consolidados[ids[0]].Consolidado!.SetoresAtivos);
        Assert.Equal(10.5m, consolidados[ids[0]].Consolidado!.VazaoTrabalho);
        Assert.Equal(4, consolidados[ids[2]].Consolidado!.SetoresAtivos);
        Assert.Equal(7m, consolidados[ids[2]].Consolidado!.VazaoTrabalho);
    }

    [Fact]
    public async Task Medidas_sao_mantidas_exatamente_como_recebidas_sem_arredondamento()
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(
            Itens(Item(id, vazao: "12.345", pressao: "3.1"))
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadoAsync(ContaId, id, CancellationToken.None);

        var consolidado = consulta.Consolidado!;
        Assert.Equal(12.345m, consolidado.VazaoTrabalho);
        Assert.Equal(3.1m, consolidado.PressaoTrabalho);
        Assert.Equal(
            "12.345",
            consolidado.VazaoTrabalho!.Value.ToString(CultureInfo.InvariantCulture)
        );
        Assert.Equal(
            "3.1",
            consolidado.PressaoTrabalho!.Value.ToString(CultureInfo.InvariantCulture)
        );
    }

    [Fact]
    public async Task Medidas_nulas_significam_sem_medida_valida_e_nao_indisponivel()
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(Itens(Item(id, setoresAtivos: 0)));
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadoAsync(ContaId, id, CancellationToken.None);

        Assert.True(consulta.Disponivel);
        Assert.Equal(0, consulta.Consolidado!.SetoresAtivos);
        Assert.Null(consulta.Consolidado.VazaoTrabalho);
        Assert.Null(consulta.Consolidado.PressaoTrabalho);
    }

    [Fact]
    public async Task Metodos_de_irrigacao_repetidos_aparecem_uma_vez()
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(
            Itens(Item(id, metodos: """["Gotejamento","Aspersão","Gotejamento"]"""))
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadoAsync(ContaId, id, CancellationToken.None);

        Assert.Equal(["Gotejamento", "Aspersão"], consulta.Consolidado!.MetodosIrrigacao);
    }

    [Theory]
    [InlineData("-1", """["Gotejamento"]""")]
    [InlineData("null", """["Gotejamento"]""")]
    [InlineData("1", "null")]
    [InlineData("1", """["Gotejamento",null]""")]
    public async Task Item_com_setores_ativos_negativo_ou_campo_ausente_fica_indisponivel(
        string setoresAtivos,
        string metodos
    )
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(
            $$"""{"itens":[{"irrigacaoId":"{{id}}","metodosIrrigacao":{{metodos}},"setoresAtivos":{{setoresAtivos}},"vazaoTrabalho":null,"pressaoTrabalho":null}]}"""
        );
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadoAsync(ContaId, id, CancellationToken.None);

        Assert.Same(ConsultaConsolidadoSetores.Indisponivel, consulta);
    }

    [Fact]
    public async Task Consolidado_de_uma_irrigacao_usa_o_endpoint_de_lote_com_um_id()
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(Itens(Item(id, setoresAtivos: 3)));
        using var host = new GatewayHost(handler);

        var consulta = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadoAsync(ContaId, id, CancellationToken.None);

        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.EndsWith($"/v1/contas/{ContaId}/irrigacoes/consolidado", request.Uri.AbsolutePath);
        Assert.Equal([id], IdsEnviados(request));
        Assert.Equal(3, consulta.Consolidado!.SetoresAtivos);
    }

    [Fact]
    public async Task Lote_vazio_devolve_dicionario_vazio_sem_requisicao()
    {
        var handler = StubHttpMessageHandler.RespondingOk(Itens());
        using var host = new GatewayHost(handler);

        var consolidados = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadosAsync(ContaId, [], CancellationToken.None);

        Assert.Empty(consolidados);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Ids_repetidos_sao_enviados_uma_vez()
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(Itens(Item(id)));
        using var host = new GatewayHost(handler);

        var consolidados = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadosAsync(ContaId, [id, id], CancellationToken.None);

        Assert.Equal([id], IdsEnviados(Assert.Single(handler.Requests)));
        Assert.Single(consolidados);
    }

    [Fact]
    public async Task Ids_nao_solicitados_na_resposta_sao_ignorados()
    {
        var id = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(Itens(Item(id), Item(Guid.NewGuid())));
        using var host = new GatewayHost(handler);

        var consolidados = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadosAsync(ContaId, [id], CancellationToken.None);

        Assert.Equal([id], consolidados.Keys);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "{}")]
    [InlineData(HttpStatusCode.NotFound, "{}")]
    [InlineData(HttpStatusCode.OK, "{}")]
    [InlineData(HttpStatusCode.OK, """{"itens":""")]
    public async Task Falha_do_lote_deixa_todas_as_irrigacoes_indisponiveis(
        HttpStatusCode status,
        string body
    )
    {
        Guid[] ids = [Guid.NewGuid(), Guid.NewGuid()];
        var handler = StubHttpMessageHandler.Responding((status, body));
        using var host = new GatewayHost(handler);

        var consolidados = await host.Gateway<ISetoresGateway>()
            .ObterConsolidadosAsync(ContaId, ids, CancellationToken.None);

        Assert.Equal(ids.Order(), consolidados.Keys.Order());
        Assert.All(
            consolidados.Values,
            consulta => Assert.Same(ConsultaConsolidadoSetores.Indisponivel, consulta)
        );
    }

    [Fact]
    public async Task Vinculos_com_erro_500_persistente_viram_nao_verificado_sem_excecao()
    {
        var handler = StubHttpMessageHandler.Responding((HttpStatusCode.InternalServerError, "{}"));
        using var host = new GatewayHost(handler);

        var verificacao = await host.Gateway<ISetoresGateway>()
            .VerificarVinculosAsync(ContaId, Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(VerificacaoVinculos.NaoVerificado, verificacao);
    }

    [Theory]
    [InlineData("""{"possuiVinculos":true}""", VerificacaoVinculos.ComVinculos)]
    [InlineData("""{"possuiVinculos":false}""", VerificacaoVinculos.SemVinculos)]
    [InlineData("""{"possuiVinculos":null}""", VerificacaoVinculos.NaoVerificado)]
    [InlineData("""{}""", VerificacaoVinculos.NaoVerificado)]
    [InlineData("""{"possuiVinculos":"sim"}""", VerificacaoVinculos.NaoVerificado)]
    public async Task Vinculos_de_setores_sao_mapeados_sem_presumir(
        string body,
        VerificacaoVinculos esperada
    )
    {
        var irrigacaoId = Guid.NewGuid();
        var handler = StubHttpMessageHandler.RespondingOk(body);
        using var host = new GatewayHost(handler);

        var verificacao = await host.Gateway<ISetoresGateway>()
            .VerificarVinculosAsync(ContaId, irrigacaoId, CancellationToken.None);

        Assert.Equal(esperada, verificacao);
        Assert.Equal(
            $"{GatewayHost.SetoresBaseUrl}/v1/contas/{ContaId}/irrigacoes/{irrigacaoId}/vinculos",
            Assert.Single(handler.Requests).Uri.ToString()
        );
    }

    private static string Itens(params string[] itens) =>
        $$"""{"itens":[{{string.Join(',', itens)}}]}""";

    private static string Item(
        Guid irrigacaoId,
        int setoresAtivos = 1,
        string metodos = """["Gotejamento"]""",
        string vazao = "null",
        string pressao = "null"
    ) =>
        $$"""{"irrigacaoId":"{{irrigacaoId}}","metodosIrrigacao":{{metodos}},"setoresAtivos":{{setoresAtivos}},"vazaoTrabalho":{{vazao}},"pressaoTrabalho":{{pressao}}}""";

    private static Guid[] IdsEnviados(RecordedRequest request)
    {
        using var body = JsonDocument.Parse(request.Body!);
        return
        [
            .. body
                .RootElement.GetProperty("irrigacaoIds")
                .EnumerateArray()
                .Select(id => id.GetGuid()),
        ];
    }
}
