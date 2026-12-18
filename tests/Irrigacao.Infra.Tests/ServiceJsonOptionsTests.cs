using System.Text.Json;
using System.Text.Json.Serialization;
using Irrigacao.Api.Infra.Json;
using Irrigacao.Infra.Tests.Fixtures;

namespace Irrigacao.Infra.Tests;

public sealed class ServiceJsonOptionsTests
{
    private static readonly JsonSerializerOptions OptionsComFormas = ServiceJsonOptions.Create([
        new AllowedJsonType(typeof(Forma), typeof(Circulo), "circulo"),
        new AllowedJsonType(typeof(Forma), typeof(Quadrado), "quadrado"),
    ]);

    [Fact]
    public void Discriminador_permitido_le_o_tipo_derivado_certo()
    {
        var forma = JsonSerializer.Deserialize<Forma>(
            """{"$type":"quadrado","lado":2}""",
            OptionsComFormas
        );

        var quadrado = Assert.IsType<Quadrado>(forma);
        Assert.Equal(2, quadrado.Lado);
    }

    [Fact]
    public void Discriminador_permitido_e_gravado_na_escrita()
    {
        var json = JsonSerializer.Serialize<Forma>(new Circulo { Raio = 1 }, OptionsComFormas);

        Assert.Equal("""{"$type":"circulo","raio":1}""", json);
    }

    [Fact]
    public void Discriminador_desconhecido_lanca_json_exception()
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<Forma>("""{"$type":"triangulo"}""", OptionsComFormas)
        );
    }

    [Fact]
    public void Nome_de_tipo_clr_lanca_json_exception()
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<Forma>(
                $$"""{"$type":"{{typeof(Circulo).FullName}}"}""",
                OptionsComFormas
            )
        );
    }

    [Fact]
    public void Nome_de_tipo_qualificado_pelo_assembly_lanca_json_exception()
    {
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<Forma>(
                JsonSerializer.Serialize(
                    new Dictionary<string, string>
                    {
                        ["$type"] = typeof(Circulo).AssemblyQualifiedName!,
                    }
                ),
                OptionsComFormas
            )
        );
    }

    [Fact]
    public void Polimorfismo_por_atributo_fora_da_lista_e_ignorado()
    {
        var animal = JsonSerializer.Deserialize<AnimalComAtributo>(
            """{"$type":"gato","nome":"Mimi"}""",
            ServiceJsonOptions.Default
        );

        Assert.IsType<AnimalComAtributo>(animal);
    }

    [Fact]
    public void Lista_do_servico_esta_vazia()
    {
        Assert.Empty(JsonTypeAllowList.Service);
    }

    [Fact]
    public void Opcoes_do_servico_usam_camel_case_e_leitura_sem_diferenciar_maiusculas()
    {
        var json = JsonSerializer.Serialize(new Circulo { Raio = 3 }, ServiceJsonOptions.Default);
        var lido = JsonSerializer.Deserialize<Circulo>(
            """{"RAIO":4}""",
            ServiceJsonOptions.Default
        );

        Assert.Equal("""{"raio":3}""", json);
        Assert.Equal(4, lido?.Raio);
    }

    [JsonPolymorphic]
    [JsonDerivedType(typeof(GatoComAtributo), "gato")]
    public class AnimalComAtributo
    {
        public string Nome { get; init; } = string.Empty;
    }

    public sealed class GatoComAtributo : AnimalComAtributo;
}
