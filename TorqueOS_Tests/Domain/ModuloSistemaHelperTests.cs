using TorqueOS_Domain.Entities;

namespace TorqueOS_Tests.Domain;

public class ModuloSistemaHelperTests
{
    [Fact]
    public void Todos_DeveConterTodosValoresDoEnum()
    {
        var valoresEnum = Enum.GetValues<ModuloSistema>();

        Assert.Equal(valoresEnum.Length, ModuloSistemaHelper.Todos.Count);
        foreach (var modulo in valoresEnum)
        {
            Assert.Contains(modulo, ModuloSistemaHelper.Todos);
        }
    }

    [Theory]
    [InlineData(ModuloSistema.Dashboard, "Modulo:Dashboard")]
    [InlineData(ModuloSistema.OrdensServico, "Modulo:OrdensServico")]
    [InlineData(ModuloSistema.PerfilEmpresa, "Modulo:PerfilEmpresa")]
    public void PolicyName_DeveAplicarPrefixoCorretamente(ModuloSistema modulo, string esperado)
    {
        Assert.Equal(esperado, ModuloSistemaHelper.PolicyName(modulo));
    }

    [Fact]
    public void MetadadosDeExibicao_TodosOsModulosDevemPossuirNomeDescricaoEIcone()
    {
        foreach (var modulo in ModuloSistemaHelper.Todos)
        {
            Assert.False(string.IsNullOrWhiteSpace(ModuloSistemaHelper.ObterNomeExibicao(modulo)));
            Assert.False(string.IsNullOrWhiteSpace(ModuloSistemaHelper.ObterDescricao(modulo)));
            Assert.False(string.IsNullOrWhiteSpace(ModuloSistemaHelper.ObterIcone(modulo)));
        }
    }

    [Fact]
    public void MetadadosDeExibicao_ModuloDesconhecido_DeveUsarFallbacks()
    {
        var invalido = (ModuloSistema)999;

        Assert.Equal("999", ModuloSistemaHelper.ObterNomeExibicao(invalido));
        Assert.Equal(string.Empty, ModuloSistemaHelper.ObterDescricao(invalido));
        Assert.Equal("extension", ModuloSistemaHelper.ObterIcone(invalido));
    }

    [Theory]
    [InlineData(0, 5, true)]
    [InlineData(5, 5, true)]
    [InlineData(6, 5, false)]
    [InlineData(1.5, 2.0, true)]
    public void Pecas_EstaAbaixoDoMinimo_DeveAvaliarLimiteCorretamente(decimal atual, decimal minimo, bool esperado)
    {
        var peca = new Pecas
        {
            QuantidadeAtual = atual,
            QuantidadeMinima = minimo
        };

        Assert.Equal(esperado, peca.EstaAbaixoDoMinimo);
    }
}
