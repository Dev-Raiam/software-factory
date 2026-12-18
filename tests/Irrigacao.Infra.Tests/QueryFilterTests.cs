using Irrigacao.Infra.Tests.Fixtures;

namespace Irrigacao.Infra.Tests;

public sealed class QueryFilterTests
{
    [Fact]
    public void Padrao_e_pagina_1_com_20_itens()
    {
        var filter = new ObterAmostras();

        Assert.Equal(1, filter.Pagina);
        Assert.Equal(20, filter.TamanhoPagina);
        Assert.Equal(20, filter.Take());
        Assert.Equal(0, filter.Skip());
    }

    [Theory]
    [InlineData(100, 100)]
    [InlineData(101, 100)]
    [InlineData(500, 100)]
    [InlineData(int.MaxValue, 100)]
    [InlineData(50, 50)]
    public void Tamanho_efetivo_da_pagina_e_limitado_a_100(int tamanhoPagina, int esperado)
    {
        Assert.Equal(esperado, new ObterAmostras { TamanhoPagina = tamanhoPagina }.Take());
    }

    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(3, 20, 40)]
    [InlineData(2, 500, 100)]
    [InlineData(int.MaxValue, 100, int.MaxValue)]
    public void Itens_a_pular_usam_o_tamanho_efetivo(int pagina, int tamanhoPagina, int esperado)
    {
        var filter = new ObterAmostras { Pagina = pagina, TamanhoPagina = tamanhoPagina };

        Assert.Equal(esperado, filter.Skip());
    }
}
