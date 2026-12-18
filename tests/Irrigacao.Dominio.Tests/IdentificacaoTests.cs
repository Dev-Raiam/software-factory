using Irrigacao.Api.Domain.Entities.Irrigacao;

namespace Irrigacao.Dominio.Tests;

public sealed class IdentificacaoTests
{
    private const string FamiliaComZwj = "\U0001F468\u200D\U0001F469\u200D\U0001F467";
    private const string BandeiraDoBrasil = "\U0001F1E7\U0001F1F7";

    [Fact]
    public void Valor_e_o_texto_sem_espacos_externos()
    {
        Assert.Equal("Pivô Central", Identificacao.Criar("  Pivô Central  ").Valor);
    }

    [Fact]
    public void Chave_de_comparacao_ignora_caixa_e_acentos()
    {
        Assert.Equal(
            Identificacao.Criar("pivo central").ChaveComparacao,
            Identificacao.Criar("PIVÔ CENTRAL").ChaveComparacao
        );
    }

    [Fact]
    public void Limite_de_40_caracteres_conta_grafemas_e_nao_unidades_utf16()
    {
        var quarenta = FamiliaComZwj + BandeiraDoBrasil + new string('a', 38);

        Assert.Equal(quarenta, Identificacao.Criar(quarenta).Valor);
        Assert.Throws<ArgumentException>(() => Identificacao.Criar(quarenta + "b"));
    }

    [Theory]
    [InlineData("Pivô\nCentral")]
    [InlineData("Pivô\u0007Central")]
    public void Texto_com_quebra_de_linha_ou_caractere_de_controle_e_recusado(string texto)
    {
        Assert.Throws<ArgumentException>(() => Identificacao.Criar(texto));
    }
}
