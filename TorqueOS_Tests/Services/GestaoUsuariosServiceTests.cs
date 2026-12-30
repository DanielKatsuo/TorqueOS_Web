using Microsoft.Extensions.Logging;
using Moq;
using TorqueOS_Domain.DTOs.Usuarios;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class GestaoUsuariosServiceTests
{
    private readonly Mock<IUsuariosRepository> _repoMock = new();
    private readonly Mock<IPasswordHasherService> _hasherMock = new();
    private readonly Mock<ITenantProvider> _tenantMock = new();
    private readonly Mock<ILogger<GestaoUsuariosService>> _loggerMock = new();
    private readonly GestaoUsuariosService _service;

    public GestaoUsuariosServiceTests()
    {
        _tenantMock.Setup(t => t.ObterEmpresaIdObrigatorio()).Returns(10);
        _service = new GestaoUsuariosService(_repoMock.Object, _hasherMock.Object, _tenantMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task CriarUsuarioAsync_QuandoEmailJaExiste_DeveRetornarErro()
    {
        _repoMock.Setup(r => r.EmailJaExisteAsync("existente@oficina.com")).ReturnsAsync(true);

        var (sucesso, mensagem) = await _service.CriarUsuarioAsync(new CriarUsuarioEmpresaDTO
        {
            Nome = "João",
            Email = "  EXISTENTE@OFICINA.COM ",
            SenhaInicial = "Senha@123"
        });

        Assert.False(sucesso);
        Assert.Contains("Já existe um usuário", mensagem);
        _repoMock.Verify(r => r.Add(It.IsAny<Usuarios>()), Times.Never);
    }

    [Fact]
    public async Task CriarUsuarioAsync_ComModuloUsuarios_DeveCriarComoAdminEAtribuirPermissoes()
    {
        _repoMock.Setup(r => r.EmailJaExisteAsync("admin@oficina.com")).ReturnsAsync(false);
        _hasherMock.Setup(h => h.HashPassword("Senha@123")).Returns("HASH_GERADO");

        Usuarios? criado = null;
        _repoMock.Setup(r => r.Add(It.IsAny<Usuarios>()))
            .Callback<Usuarios>(u =>
            {
                u.ID_Usuario = 77;
                criado = u;
            })
            .Returns(Task.CompletedTask);

        var (sucesso, _) = await _service.CriarUsuarioAsync(new CriarUsuarioEmpresaDTO
        {
            Nome = "  Ana Admin ",
            Email = "ADMIN@oficina.com",
            SenhaInicial = "Senha@123",
            Modulos = [ModuloSistema.Dashboard, ModuloSistema.Usuarios, ModuloSistema.Dashboard]
        });

        Assert.True(sucesso);
        Assert.NotNull(criado);
        Assert.Equal(10, criado!.EmpresaId);
        Assert.Equal("Ana Admin", criado.Nome);
        Assert.Equal("admin@oficina.com", criado.Email);
        Assert.Equal("Admin", criado.Perfil);
        Assert.False(criado.IsDono);
        Assert.Equal("HASH_GERADO", criado.SenhaHash);
        _repoMock.Verify(r => r.AtualizarPermissoesAsync(
            77,
            10,
            It.Is<IEnumerable<ModuloSistema>>(m => m.Count() == 2)), Times.Once);
    }

    [Fact]
    public async Task EditarUsuarioAsync_TentativaDeDesativarDono_DeveBloquear()
    {
        _repoMock.Setup(r => r.ObterPorIdComPermissoesAsync(1, false))
            .ReturnsAsync(new Usuarios { ID_Usuario = 1, IsDono = true, Ativo = true });

        var (sucesso, mensagem) = await _service.EditarUsuarioAsync(new EditarUsuarioEmpresaDTO
        {
            Id = 1,
            Nome = "Dono",
            Ativo = false
        }, usuarioLogadoId: 2);

        Assert.False(sucesso);
        Assert.Contains("proprietário (Dono)", mensagem);
        _repoMock.Verify(r => r.Update(It.IsAny<Usuarios>()), Times.Never);
    }

    [Fact]
    public async Task EditarUsuarioAsync_TentativaDeDesativarPropriaConta_DeveBloquear()
    {
        _repoMock.Setup(r => r.ObterPorIdComPermissoesAsync(5, false))
            .ReturnsAsync(new Usuarios { ID_Usuario = 5, IsDono = false, Ativo = true });

        var (sucesso, mensagem) = await _service.EditarUsuarioAsync(new EditarUsuarioEmpresaDTO
        {
            Id = 5,
            Nome = "Carlos",
            Ativo = false,
            Modulos = [ModuloSistema.Usuarios]
        }, usuarioLogadoId: 5);

        Assert.False(sucesso);
        Assert.Contains("própria conta", mensagem);
    }

    [Fact]
    public async Task EditarUsuarioAsync_TentativaDeRemoverPropriaPermissaoUsuarios_DeveBloquear()
    {
        _repoMock.Setup(r => r.ObterPorIdComPermissoesAsync(5, false))
            .ReturnsAsync(new Usuarios { ID_Usuario = 5, IsDono = false, Ativo = true });

        var (sucesso, mensagem) = await _service.EditarUsuarioAsync(new EditarUsuarioEmpresaDTO
        {
            Id = 5,
            Nome = "Carlos",
            Ativo = true,
            Modulos = [ModuloSistema.Dashboard]
        }, usuarioLogadoId: 5);

        Assert.False(sucesso);
        Assert.Contains("própria permissão", mensagem);
    }

    [Fact]
    public async Task RedefinirSenhaAsync_TerceiroTentandoRedefinirSenhaDoDono_DeveBloquear()
    {
        _repoMock.Setup(r => r.ObterPorIdComPermissoesAsync(1, false))
            .ReturnsAsync(new Usuarios { ID_Usuario = 1, IsDono = true });

        var (sucesso, mensagem) = await _service.RedefinirSenhaAsync(new RedefinirSenhaUsuarioEmpresaDTO
        {
            Id = 1,
            NovaSenha = "Nova@1234"
        }, usuarioLogadoId: 2);

        Assert.False(sucesso);
        Assert.Contains("próprio proprietário", mensagem);
        _repoMock.Verify(r => r.AtualizarSenhaAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ListarUsuariosAsync_DonoDeveRetornarTodosOsModulosPermitidos()
    {
        _repoMock.Setup(r => r.ListarDaEmpresaComPermissoesAsync()).ReturnsAsync(
        [
            new Usuarios { ID_Usuario = 1, Nome = "Dono", Email = "dono@x.com", IsDono = true, Ativo = true }
        ]);

        var lista = await _service.ListarUsuariosAsync();

        Assert.Single(lista);
        Assert.Equal("Admin", lista[0].Perfil);
        Assert.Equal(ModuloSistemaHelper.Todos.Count, lista[0].ModulosPermitidos.Count);
    }
}
