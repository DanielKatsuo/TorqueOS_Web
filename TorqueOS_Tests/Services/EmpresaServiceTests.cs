using Microsoft.Extensions.Logging;
using Moq;
using TorqueOS_Domain.DTOs.Empresa;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class EmpresaServiceTests
{
    private readonly Mock<IEmpresaRepository> _empresaRepoMock = new();
    private readonly Mock<ITenantProvider> _tenantProviderMock = new();
    private readonly Mock<ILogger<EmpresaService>> _loggerMock = new();
    private readonly EmpresaService _service;

    public EmpresaServiceTests()
    {
        _service = new EmpresaService(_empresaRepoMock.Object, _tenantProviderMock.Object, _loggerMock.Object);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ObterEmpresaAtualAsync_SemTenantValido_DeveRetornarNull(int? empresaId)
    {
        _tenantProviderMock.Setup(t => t.EmpresaId).Returns(empresaId);

        var resultado = await _service.ObterEmpresaAtualAsync();

        Assert.Null(resultado);
        _empresaRepoMock.Verify(r => r.ObterPorIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task ObterEmpresaAtualAsync_QuandoEmpresaEncontrada_DeveMapearCampos()
    {
        var empresa = new Empresa
        {
            Id = 10,
            NomeFantasia = "Oficina Torque",
            RazaoSocial = "Torque Ltda",
            CNPJ = "12.345.678/0001-99",
            Email = "contato@torque.com",
            Estado = "SP",
            Ativo = true
        };

        _tenantProviderMock.Setup(t => t.EmpresaId).Returns(10);
        _empresaRepoMock.Setup(r => r.ObterPorIdAsync(10)).ReturnsAsync(empresa);

        var resultado = await _service.ObterEmpresaAtualAsync();

        Assert.NotNull(resultado);
        Assert.Equal(10, resultado.Id);
        Assert.Equal("Oficina Torque", resultado.NomeFantasia);
        Assert.Equal("SP", resultado.Estado);
    }

    [Fact]
    public async Task AtualizarPerfilAsync_QuandoValido_DeveNormalizarCamposEPreservarLogoQuandoNull()
    {
        var empresa = new Empresa
        {
            Id = 10,
            NomeFantasia = "Antigo",
            LogoUrl = "/uploads/logo-atual.png"
        };

        var dto = new EmpresaPerfilDTO
        {
            NomeFantasia = "  Nova Oficina  ",
            RazaoSocial = "   ",
            Email = "  CONTATO@OFICINA.COM  ",
            Estado = "  sp ",
            LogoUrl = null
        };

        _tenantProviderMock.Setup(t => t.ObterEmpresaIdObrigatorio()).Returns(10);
        _empresaRepoMock.Setup(r => r.ObterPorIdAsync(10)).ReturnsAsync(empresa);
        _empresaRepoMock.Setup(r => r.AtualizarAsync(empresa)).ReturnsAsync(empresa);

        var (sucesso, mensagem) = await _service.AtualizarPerfilAsync(dto);

        Assert.True(sucesso);
        Assert.Contains("sucesso", mensagem, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Nova Oficina", empresa.NomeFantasia);
        Assert.Null(empresa.RazaoSocial);
        Assert.Equal("contato@oficina.com", empresa.Email);
        Assert.Equal("SP", empresa.Estado);
        Assert.Equal("/uploads/logo-atual.png", empresa.LogoUrl);
        _empresaRepoMock.Verify(r => r.AtualizarAsync(empresa), Times.Once);
    }

    [Fact]
    public async Task AtualizarPerfilAsync_QuandoEmpresaNaoExiste_DeveRetornarFalso()
    {
        _tenantProviderMock.Setup(t => t.ObterEmpresaIdObrigatorio()).Returns(99);
        _empresaRepoMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Empresa?)null);

        var (sucesso, mensagem) = await _service.AtualizarPerfilAsync(new EmpresaPerfilDTO { NomeFantasia = "Teste" });

        Assert.False(sucesso);
        Assert.Equal("Empresa não encontrada.", mensagem);
    }

    [Fact]
    public async Task AtualizarPerfilAsync_QuandoOcorreExcecao_DeveRetornarErroAmigavel()
    {
        _tenantProviderMock.Setup(t => t.ObterEmpresaIdObrigatorio()).Throws(new UnauthorizedAccessException("Sem tenant"));

        var (sucesso, mensagem) = await _service.AtualizarPerfilAsync(new EmpresaPerfilDTO { NomeFantasia = "Teste" });

        Assert.False(sucesso);
        Assert.Contains("Não foi possível atualizar", mensagem);
    }
}
