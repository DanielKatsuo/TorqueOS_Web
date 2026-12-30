using Moq;
using TorqueOS_Domain.DTOs.Pecas;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class PecasServiceTests
{
    private readonly Mock<IPecasRepository> _repoMock = new();
    private readonly PecasService _service;

    public PecasServiceTests()
    {
        _service = new PecasService(_repoMock.Object);
    }

    [Fact]
    public async Task CadastrarPeca_ComEstoqueInicialPositivo_DeveNormalizarCamposERegistrarMovimentacaoInicial()
    {
        var dto = new CadastrarPecaDTO
        {
            CodigoSKU = "  flt-001 ",
            Nome = "  Filtro de Óleo  ",
            Categoria = "  ",
            UnidadeMedida = "  ",
            QuantidadeAtual = 10,
            QuantidadeMinima = -5,
            PrecoCusto = -10,
            PrecoVenda = 45.90m
        };

        _repoMock.Setup(r => r.ObterPorSku("flt-001")).ReturnsAsync((Pecas?)null);
        _repoMock.Setup(r => r.AddEntity(It.IsAny<Pecas>()))
            .ReturnsAsync((Pecas p) =>
            {
                p.ID_Peca = 100;
                return p;
            });

        MovimentacoesEstoque? movSalva = null;
        _repoMock.Setup(r => r.AdicionarMovimentacao(It.IsAny<MovimentacoesEstoque>()))
            .Callback<MovimentacoesEstoque>(m => movSalva = m)
            .Returns(Task.CompletedTask);

        var peca = await _service.CadastrarPeca(dto, idUsuario: 7);

        Assert.Equal("FLT-001", peca.CodigoSKU);
        Assert.Equal("Filtro de Óleo", peca.Nome);
        Assert.Equal("Geral", peca.Categoria);
        Assert.Equal("UN", peca.UnidadeMedida);
        Assert.Equal(10, peca.QuantidadeAtual);
        Assert.Equal(0, peca.QuantidadeMinima);
        Assert.Equal(0, peca.PrecoCusto);
        Assert.Equal(45.90m, peca.PrecoVenda);
        Assert.True(peca.Ativo);

        Assert.NotNull(movSalva);
        Assert.Equal(100, movSalva!.ID_Peca);
        Assert.Equal(TipoMovimentacao.Entrada, movSalva.Tipo);
        Assert.Equal(0, movSalva.SaldoAnterior);
        Assert.Equal(10, movSalva.SaldoPosterior);
        Assert.Equal(7, movSalva.ID_Usuario);
    }

    [Fact]
    public async Task CadastrarPeca_ComSkuDuplicado_DeveLancarInvalidOperationException()
    {
        _repoMock.Setup(r => r.ObterPorSku("SKU-1")).ReturnsAsync(new Pecas { ID_Peca = 1, CodigoSKU = "SKU-1" });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CadastrarPeca(new CadastrarPecaDTO { CodigoSKU = "SKU-1", Nome = "Vela" }));
    }

    [Theory]
    [InlineData("", "SKU-1")]
    [InlineData("Vela", "")]
    public async Task CadastrarPeca_ComNomeOuSkuVazio_DeveLancarArgumentException(string nome, string sku)
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CadastrarPeca(new CadastrarPecaDTO { Nome = nome, CodigoSKU = sku }));
    }

    [Fact]
    public async Task ExcluirPeca_QuandoExiste_DeveExecutarSoftDelete()
    {
        var peca = new Pecas { ID_Peca = 5, Ativo = true };
        _repoMock.Setup(r => r.GetById(5)).ReturnsAsync(peca);

        var ok = await _service.ExcluirPeca(5);

        Assert.True(ok);
        Assert.False(peca.Ativo);
        _repoMock.Verify(r => r.Update(peca), Times.Once);
    }

    [Fact]
    public async Task MovimentarEstoque_EntradaComNovoPrecoCusto_DeveSomarSaldoEAtualizarCusto()
    {
        var peca = new Pecas { ID_Peca = 1, Ativo = true, QuantidadeAtual = 5, PrecoCusto = 20m, UnidadeMedida = "UN" };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(peca);

        var ok = await _service.MovimentarEstoque(new MovimentarEstoqueDTO
        {
            ID_Peca = 1,
            Tipo = TipoMovimentacao.Entrada,
            Quantidade = 3,
            NovoPrecoCusto = 25.50m
        });

        Assert.True(ok);
        Assert.Equal(8, peca.QuantidadeAtual);
        Assert.Equal(25.50m, peca.PrecoCusto);
        _repoMock.Verify(r => r.AdicionarMovimentacao(It.Is<MovimentacoesEstoque>(m =>
            m.Tipo == TipoMovimentacao.Entrada &&
            m.SaldoAnterior == 5 &&
            m.SaldoPosterior == 8 &&
            m.Quantidade == 3)), Times.Once);
    }

    [Fact]
    public async Task MovimentarEstoque_SaidaComSaldoInsuficiente_DeveLancarInvalidOperationException()
    {
        var peca = new Pecas { ID_Peca = 1, Ativo = true, QuantidadeAtual = 2, UnidadeMedida = "UN" };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(peca);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MovimentarEstoque(new MovimentarEstoqueDTO
        {
            ID_Peca = 1,
            Tipo = TipoMovimentacao.Saida,
            Quantidade = 5
        }));

        _repoMock.Verify(r => r.Update(It.IsAny<Pecas>()), Times.Never);
    }

    [Fact]
    public async Task MovimentarEstoque_Ajuste_DeveDefinirNovoSaldoERegistrarDiferencaAbsoluta()
    {
        var peca = new Pecas { ID_Peca = 1, Ativo = true, QuantidadeAtual = 10 };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(peca);

        await _service.MovimentarEstoque(new MovimentarEstoqueDTO
        {
            ID_Peca = 1,
            Tipo = TipoMovimentacao.Ajuste,
            Quantidade = 7,
            Observacao = "Inventário físico"
        });

        Assert.Equal(7, peca.QuantidadeAtual);
        _repoMock.Verify(r => r.AdicionarMovimentacao(It.Is<MovimentacoesEstoque>(m =>
            m.Tipo == TipoMovimentacao.Ajuste &&
            m.Quantidade == 3 &&
            m.SaldoAnterior == 10 &&
            m.SaldoPosterior == 7 &&
            m.Observacao == "Inventário físico")), Times.Once);
    }

    [Fact]
    public async Task MovimentarEstoque_PecaInativa_DeveLancarInvalidOperationException()
    {
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(new Pecas { ID_Peca = 1, Ativo = false });

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MovimentarEstoque(new MovimentarEstoqueDTO
        {
            ID_Peca = 1,
            Tipo = TipoMovimentacao.Entrada,
            Quantidade = 1
        }));
    }

    [Fact]
    public async Task ObterTodas_DeveFiltrarEOrdenarAbaixoDoMinimoPrimeiro()
    {
        var lista = new List<Pecas>
        {
            new() { ID_Peca = 1, Nome = "Pastilha Freio", CodigoSKU = "PF-01", Categoria = "Freios", QuantidadeAtual = 10, QuantidadeMinima = 2 },
            new() { ID_Peca = 2, Nome = "Disco Freio", CodigoSKU = "DF-01", Categoria = "Freios", QuantidadeAtual = 1, QuantidadeMinima = 3 },
            new() { ID_Peca = 3, Nome = "Óleo 5W30", CodigoSKU = "OL-01", Categoria = "Motor", QuantidadeAtual = 1, QuantidadeMinima = 5 }
        };

        _repoMock.Setup(r => r.ObterTodasAtivas()).ReturnsAsync(lista);

        var resultado = (await _service.ObterTodas(termoPesquisa: "freio", categoria: "Freios")).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal("Disco Freio", resultado[0].Nome); // abaixo do mínimo vem primeiro
        Assert.Equal("Pastilha Freio", resultado[1].Nome);
    }

    [Fact]
    public async Task DebitarEEstornarPecaPorServico_ComQuantidadeInvalida_DeveLancarArgumentOutOfRangeException()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.DebitarPecaPorServico(1, 0, 10));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.EstornarPecaPorServico(1, -2, 10));
    }

    [Fact]
    public async Task DebitarPecaPorServico_QuandoValido_DeveGerarSaidaVinculadaAoServico()
    {
        var peca = new Pecas { ID_Peca = 1, Ativo = true, QuantidadeAtual = 10 };
        _repoMock.Setup(r => r.GetById(1)).ReturnsAsync(peca);

        var ok = await _service.DebitarPecaPorServico(1, 2, idServico: 55, idUsuario: 3);

        Assert.True(ok);
        Assert.Equal(8, peca.QuantidadeAtual);
        _repoMock.Verify(r => r.AdicionarMovimentacao(It.Is<MovimentacoesEstoque>(m =>
            m.Tipo == TipoMovimentacao.Saida &&
            m.ID_Servico == 55 &&
            m.ID_Usuario == 3)), Times.Once);
    }
}
