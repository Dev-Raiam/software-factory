using Irrigacao.Api.Infra.Json;
using Irrigacao.Api.Infra.OpenApi;
using Irrigacao.Infra.Tests.Fixtures;
using Irrigacao.Infra.Tests.Fixtures.Features.Amostra;
using Irrigacao.Infra.Tests.Fixtures.Features.Amostra.Item;
using Irrigacao.Infra.Tests.Fixtures.Features.Amostra.Response;

namespace Irrigacao.Infra.Tests;

public sealed class SchemaReferenceNamingTests
{
    public static TheoryData<Type, string> NomesDeFeature =>
        new()
        {
            { typeof(AdicionarAmostra), "Request.Amostra.AdicionarAmostra" },
            { typeof(ObterAmostra), "Request.Amostra.ObterAmostra" },
            { typeof(AdicionarItem), "Request.Amostra.Item.AdicionarItem" },
            { typeof(Detalhe), "Response.Amostra.Detalhe" },
            {
                typeof(Fixtures.Features.Amostra.Item.Response.Resumo),
                "Response.Amostra.Item.Resumo"
            },
        };

    [Theory]
    [MemberData(nameof(NomesDeFeature))]
    public void Tipo_de_feature_recebe_nome_pelo_segmento_features(Type type, string esperado)
    {
        var typeInfo = ServiceJsonOptions.Default.GetTypeInfo(type);

        Assert.Equal(esperado, SchemaReferenceNaming.CreateReferenceId(typeInfo));
    }

    [Theory]
    [InlineData(typeof(AuxiliarDeAmostra))]
    [InlineData(typeof(Circulo))]
    [InlineData(typeof(RegistrarAmostra))]
    public void Outros_tipos_mantem_o_nome_padrao(Type type)
    {
        Assert.Null(SchemaReferenceNaming.FeatureSchemaName(type));
        Assert.Equal(
            type.Name,
            SchemaReferenceNaming.CreateReferenceId(ServiceJsonOptions.Default.GetTypeInfo(type))
        );
    }
}
