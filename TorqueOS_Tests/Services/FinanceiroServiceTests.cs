using Moq;
using TorqueOS_Domain.DTOs.Financeiro;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class FinanceiroServiceTests
{
    private readonly Mock<IFinanceiroRepository> _repoMock = new();
    private readonly FinanceiroService _service;

    public FinanceiroServiceTests()
    {
        _service = new FinanceiroService(_repoMock.Object);
    }

    [Fact]
    public async Task CadastrarLancamento_ComDataPagamentoEPendente_DeveMarcarComoPago()
    {
        var hoje = DateOnly.FromDateTime(DateTime.Now);
        var dto = new CadastrarLancamentoDTO
        {
            Tipo = TipoLancamento.Receita,
            Descricao = "  Troca de óleo  ",
            Valor = 250m,
            DataVencimento = hoje,
            DataPagamento = hoje,
            Status = StatusLancamento.Pendente,
            FormaPagamento = FormaPagamento.Pix,
            Categoria = null!
        };

        _repoMock.Setup(r => r.AddEntity(It.IsAny<LancamentosFinanceiros>()))
            .ReturnsAsync((LancamentosFinanceiros l) => l);

        var resultado = await _service.CadastrarLancamento(dto);

        Assert.Equal(StatusLancamento.Pago, resultado.Status);
        Assert.Equal("Troca de óleo", resultado.Descricao);
        Assert.Equal("Serviços / Mão de Obra", resultado.Categoria);
    }

    [Fact]
    public async Task CadastrarLancamento_SemDataPagamentoEVencido_DeveMarcarComoAtrasado()
    {
        var ontem = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));
        var dto = new CadastrarLancamentoDTO
        {
            Tipo = TipoLancamento.Despesa,
            Descricao = "Aluguel",
            Valor = 1500m,
            DataVencimento = ontem,
            DataPagamento = null,
            Status = StatusLancamento.Pendente,
            Categoria = null!
        };

        _repoMock.Setup(r => r.AddEntity(It.IsAny<LancamentosFinanceiros>()))
            .ReturnsAsync((LancamentosFinanceiros l) => l);

        var resultado = await _service.CadastrarLancamento(dto);

        Assert.Equal(StatusLancamento.Atrasado, resultado.Status);
        Assert.Equal("Despesas Gerais", resultado.Categoria);
    }

    [Fact]
    public async Task DarBaixaLancamento_QuandoExiste_DeveAtualizarPagamentoEStatusPago()
    {
        var lancamento = new LancamentosFinanceiros
        {
            ID_Lancamento = 15,
            Status = StatusLancamento.Pendente
        };
        var dataPagamento = new DateOnly(2026, 12, 10);

        _repoMock.Setup(r => r.GetById(15)).ReturnsAsync(lancamento);
        _repoMock.Setup(r => r.Update(lancamento)).Returns(Task.CompletedTask);

        var ok = await _service.DarBaixaLancamento(new BaixaLancamentoDTO
        {
            ID_Lancamento = 15,
            DataPagamento = dataPagamento,
            FormaPagamento = FormaPagamento.CartaoCredito
        });

        Assert.True(ok);
        Assert.Equal(StatusLancamento.Pago, lancamento.Status);
        Assert.Equal(dataPagamento, lancamento.DataPagamento);
        Assert.Equal(FormaPagamento.CartaoCredito, lancamento.FormaPagamento);
    }

    [Fact]
    public async Task DarBaixaLancamento_QuandoNaoExiste_DeveRetornarFalse()
    {
        _repoMock.Setup(r => r.GetById(999)).ReturnsAsync((LancamentosFinanceiros?)null);

        var ok = await _service.DarBaixaLancamento(new BaixaLancamentoDTO { ID_Lancamento = 999 });

        Assert.False(ok);
        _repoMock.Verify(r => r.Update(It.IsAny<LancamentosFinanceiros>()), Times.Never);
    }

    [Fact]
    public async Task ExcluirLancamento_QuandoExiste_DeveChamarDelete()
    {
        _repoMock.Setup(r => r.GetById(7)).ReturnsAsync(new LancamentosFinanceiros { ID_Lancamento = 7 });
        _repoMock.Setup(r => r.Delete(7)).Returns(Task.CompletedTask);

        var ok = await _service.ExcluirLancamento(7);

        Assert.True(ok);
        _repoMock.Verify(r => r.Delete(7), Times.Once);
    }

    [Fact]
    public async Task GerarReceitaDeServico_QuandoNaoExiste_DeveCriarNovoLancamentoFormatado()
    {
        _repoMock.Setup(r => r.ObterPorServicoId(42)).ReturnsAsync((LancamentosFinanceiros?)null);
        _repoMock.Setup(r => r.AddEntity(It.IsAny<LancamentosFinanceiros>()))
            .ReturnsAsync((LancamentosFinanceiros l) => l);

        var dtPag = new DateOnly(2026, 12, 11);
        var resultado = await _service.GerarReceitaDeServico(42, 890.50m, FormaPagamento.CartaoDebito, dtPag);

        Assert.Equal(TipoLancamento.Receita, resultado.Tipo);
        Assert.Equal("Ordem de Serviço #00042", resultado.Descricao);
        Assert.Equal(890.50m, resultado.Valor);
        Assert.Equal(StatusLancamento.Pago, resultado.Status);
        Assert.Equal(dtPag, resultado.DataPagamento);
        Assert.Equal(42, resultado.ID_Servico);
    }

    [Fact]
    public async Task GerarReceitaDeServico_QuandoJaExiste_DeveAtualizarValorEFormaPagamento()
    {
        var existente = new LancamentosFinanceiros
        {
            ID_Lancamento = 3,
            ID_Servico = 42,
            Valor = 500m,
            Status = StatusLancamento.Pendente
        };

        _repoMock.Setup(r => r.ObterPorServicoId(42)).ReturnsAsync(existente);
        _repoMock.Setup(r => r.Update(existente)).Returns(Task.CompletedTask);

        var dtPag = new DateOnly(2026, 12, 11);
        var resultado = await _service.GerarReceitaDeServico(42, 750m, FormaPagamento.Pix, dtPag);

        Assert.Same(existente, resultado);
        Assert.Equal(750m, existente.Valor);
        Assert.Equal(StatusLancamento.Pago, existente.Status);
        Assert.Equal(dtPag, existente.DataPagamento);
        _repoMock.Verify(r => r.Update(existente), Times.Once);
        _repoMock.Verify(r => r.AddEntity(It.IsAny<LancamentosFinanceiros>()), Times.Never);
    }

    [Fact]
    public async Task SincronizarStatusServicoFinanceiro_QuandoConcluidoSemLancamentoEValorPositivo_DeveCriarReceitaPaga()
    {
        _repoMock.Setup(r => r.ObterPorServicoId(12)).ReturnsAsync((LancamentosFinanceiros?)null);
        LancamentosFinanceiros? salvo = null;
        _repoMock.Setup(r => r.AddEntity(It.IsAny<LancamentosFinanceiros>()))
            .Callback<LancamentosFinanceiros>(l => salvo = l)
            .ReturnsAsync((LancamentosFinanceiros l) => l);

        var dataSaida = new DateOnly(2026, 12, 11);
        await _service.SincronizarStatusServicoFinanceiro(12, StatusServico.Concluido, 1200m, dataSaida, 5);

        Assert.NotNull(salvo);
        Assert.Equal(StatusLancamento.Pago, salvo!.Status);
        Assert.Equal(1200m, salvo.Valor);
        Assert.Equal(5, salvo.ID_Cliente);
        Assert.Equal(dataSaida, salvo.DataPagamento);
    }

    [Fact]
    public async Task SincronizarStatusServicoFinanceiro_QuandoCancelado_DeveMarcarLancamentoComoCancelado()
    {
        var lancamento = new LancamentosFinanceiros { ID_Lancamento = 8, Status = StatusLancamento.Pago };
        _repoMock.Setup(r => r.ObterPorServicoId(12)).ReturnsAsync(lancamento);
        _repoMock.Setup(r => r.Update(lancamento)).Returns(Task.CompletedTask);

        await _service.SincronizarStatusServicoFinanceiro(12, StatusServico.Cancelado, 1200m);

        Assert.Equal(StatusLancamento.Cancelado, lancamento.Status);
        _repoMock.Verify(r => r.Update(lancamento), Times.Once);
    }

    [Fact]
    public async Task SincronizarStatusServicoFinanceiro_QuandoRevertidoParaEmAndamento_DeveExcluirLancamento()
    {
        var lancamento = new LancamentosFinanceiros { ID_Lancamento = 8, Status = StatusLancamento.Pago };
        _repoMock.Setup(r => r.ObterPorServicoId(12)).ReturnsAsync(lancamento);
        _repoMock.Setup(r => r.Delete(8)).Returns(Task.CompletedTask);

        await _service.SincronizarStatusServicoFinanceiro(12, StatusServico.EmAndamento, 1200m);

        _repoMock.Verify(r => r.Delete(8), Times.Once);
    }

    [Fact]
    public async Task SincronizarValorServicoFinanceiro_QuandoExiste_DeveAtualizarValor()
    {
        var lancamento = new LancamentosFinanceiros { ID_Lancamento = 4, Valor = 100m };
        _repoMock.Setup(r => r.ObterPorServicoId(20)).ReturnsAsync(lancamento);

        await _service.SincronizarValorServicoFinanceiro(20, 350m);

        Assert.Equal(350m, lancamento.Valor);
        _repoMock.Verify(r => r.Update(lancamento), Times.Once);
    }

    [Fact]
    public async Task RemoverLancamentoPorServico_QuandoExiste_DeveExcluirPorIdDoLancamento()
    {
        var lancamento = new LancamentosFinanceiros { ID_Lancamento = 33 };
        _repoMock.Setup(r => r.ObterPorServicoId(20)).ReturnsAsync(lancamento);

        await _service.RemoverLancamentoPorServico(20);

        _repoMock.Verify(r => r.Delete(33), Times.Once);
    }
}
