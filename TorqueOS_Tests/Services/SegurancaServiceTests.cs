using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Moq;
using TorqueOS_Domain.DTOs.Seguranca;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Services.Services;

namespace TorqueOS_Tests.Services;

public class SegurancaServiceTests
{
    private readonly Mock<IUsuariosRepository> _repoMock = new();
    private readonly Mock<IPasswordHasherService> _hasherMock = new();
    private readonly Mock<ILogger<SegurancaService>> _loggerMock = new();
    private readonly SegurancaService _service;

    public SegurancaServiceTests()
    {
        _service = new SegurancaService(_repoMock.Object, _hasherMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task AutenticarAsync_QuandoUsuarioNaoExiste_DeveRetornarCredenciaisInvalidas()
    {
        _repoMock.Setup(r => r.ObterPorEmailAsync("naoexiste@x.com")).ReturnsAsync((Usuarios?)null);

        var (sucesso, mensagem, usuario) = await _service.AutenticarAsync(
            new LoginDTO { Email = "naoexiste@x.com", Senha = "123" }, "127.0.0.1", "TestAgent");

        Assert.False(sucesso);
        Assert.Equal("E-mail ou senha inválidos.", mensagem);
        Assert.Null(usuario);
        _repoMock.Verify(r => r.RegistrarLogAcessoAsync(null, null, "naoexiste@x.com", false, It.IsAny<string>(), "127.0.0.1", "TestAgent"), Times.Once);
    }

    [Fact]
    public async Task AutenticarAsync_QuandoUsuarioOuEmpresaInativos_DeveBloquear()
    {
        var user = new Usuarios
        {
            ID_Usuario = 1,
            EmpresaId = 10,
            Ativo = true,
            Empresa = new Empresa { Id = 10, Ativo = false }
        };
        _repoMock.Setup(r => r.ObterPorEmailAsync("a@b.com")).ReturnsAsync(user);

        var (sucesso, mensagem, _) = await _service.AutenticarAsync(
            new LoginDTO { Email = "a@b.com", Senha = "123" }, null, null);

        Assert.False(sucesso);
        Assert.Equal("E-mail ou senha inválidos.", mensagem);
    }

    [Fact]
    public async Task AutenticarAsync_QuandoContaBloqueadaPorLockout_DeveRetornarMensagemDeBloqueio()
    {
        var user = new Usuarios
        {
            ID_Usuario = 1,
            EmpresaId = 10,
            Ativo = true,
            Empresa = new Empresa { Id = 10, Ativo = true },
            BloqueioAte = DateTime.UtcNow.AddMinutes(10)
        };
        _repoMock.Setup(r => r.ObterPorEmailAsync("a@b.com")).ReturnsAsync(user);

        var (sucesso, mensagem, _) = await _service.AutenticarAsync(
            new LoginDTO { Email = "a@b.com", Senha = "123" }, null, null);

        Assert.False(sucesso);
        Assert.Contains("Conta bloqueada temporariamente", mensagem);
        _hasherMock.Verify(h => h.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task AutenticarAsync_QuandoSenhaIncorreta_DeveRegistrarTentativaFalha()
    {
        var user = new Usuarios
        {
            ID_Usuario = 2,
            EmpresaId = 10,
            Ativo = true,
            SenhaHash = "HASH",
            Empresa = new Empresa { Id = 10, Ativo = true }
        };
        _repoMock.Setup(r => r.ObterPorEmailAsync("a@b.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.VerifyPassword("HASH", "errada")).Returns(false);

        var (sucesso, mensagem, _) = await _service.AutenticarAsync(
            new LoginDTO { Email = "a@b.com", Senha = "errada" }, null, null);

        Assert.False(sucesso);
        Assert.Equal("E-mail ou senha inválidos.", mensagem);
        _repoMock.Verify(r => r.RegistrarTentativaFalhaAsync(2), Times.Once);
    }

    [Fact]
    public async Task AutenticarAsync_QuandoCredenciaisValidas_DeveRetornarUsuarioAutenticadoComPermissoes()
    {
        var user = new Usuarios
        {
            ID_Usuario = 3,
            EmpresaId = 10,
            Nome = "João Operador",
            Email = "joao@oficina.com",
            Perfil = "Operador",
            IsDono = false,
            Ativo = true,
            SenhaHash = "HASH",
            SecurityStamp = "STAMP123",
            Empresa = new Empresa { Id = 10, NomeFantasia = "Oficina Pro", Ativo = true },
            Permissoes =
            [
                new UsuarioPermissao { Modulo = ModuloSistema.Dashboard, PodeAcessar = true },
                new UsuarioPermissao { Modulo = ModuloSistema.Financeiro, PodeAcessar = false }
            ]
        };

        _repoMock.Setup(r => r.ObterPorEmailAsync("joao@oficina.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.VerifyPassword("HASH", "Senha@123")).Returns(true);

        var (sucesso, mensagem, autenticado) = await _service.AutenticarAsync(
            new LoginDTO { Email = "joao@oficina.com", Senha = "Senha@123", LembrarMe = true }, "10.0.0.1", "Mozilla");

        Assert.True(sucesso);
        Assert.Null(mensagem);
        Assert.NotNull(autenticado);
        Assert.Equal(3, autenticado!.IdUsuario);
        Assert.Equal(10, autenticado.EmpresaId);
        Assert.Equal("Oficina Pro", autenticado.NomeEmpresa);
        Assert.Equal("STAMP123", autenticado.SecurityStamp);
        Assert.True(autenticado.LembrarMe);
        Assert.Single(autenticado.ModulosPermitidos);
        Assert.Contains(ModuloSistema.Dashboard, autenticado.ModulosPermitidos);

        _repoMock.Verify(r => r.AtualizarUltimoLoginAsync(3), Times.Once);
        _repoMock.Verify(r => r.ExpurgarLogsAcessoAntigosAsync(14), Times.Once);
    }

    [Fact]
    public async Task CadastrarOficinaAsync_QuandoEmailNovo_DeveCriarEmpresaEDonoComTodosModulos()
    {
        _repoMock.Setup(r => r.EmailJaExisteAsync("dono@oficina.com")).ReturnsAsync(false);
        _hasherMock.Setup(h => h.HashPassword("Senha@123")).Returns("HASH_DONO");
        _repoMock.Setup(r => r.CriarOficinaComDonoTransacionalAsync(
                It.IsAny<Empresa>(),
                It.IsAny<Usuarios>(),
                It.IsAny<IEnumerable<ModuloSistema>>()))
            .ReturnsAsync((Empresa e, Usuarios u, IEnumerable<ModuloSistema> _) =>
            {
                e.Id = 50;
                u.ID_Usuario = 100;
                u.EmpresaId = 50;
                return (e, u);
            });

        var (sucesso, _, autenticado) = await _service.CadastrarOficinaAsync(new CadastrarUsuarioDTO
        {
            NomeFantasia = "  Torque Master  ",
            Nome = "  Daniel ",
            Email = "  DONO@OFICINA.COM ",
            Senha = "Senha@123",
            ConfirmarSenha = "Senha@123",
            EstadoEmpresa = "sp"
        }, null, null);

        Assert.True(sucesso);
        Assert.NotNull(autenticado);
        Assert.Equal(50, autenticado!.EmpresaId);
        Assert.Equal(100, autenticado.IdUsuario);
        Assert.True(autenticado.IsDono);
        Assert.Equal("Admin", autenticado.Perfil);
        Assert.Equal(ModuloSistemaHelper.Todos.Count, autenticado.ModulosPermitidos.Count);
    }

    [Fact]
    public async Task AlterarSenhaAsync_QuandoNovaSenhaIgualAAtual_DeveRejeitar()
    {
        var user = new Usuarios { ID_Usuario = 5, Ativo = true, SenhaHash = "HASH_ATUAL" };
        _repoMock.Setup(r => r.ObterPorIdComPermissoesAsync(5, true)).ReturnsAsync(user);
        _hasherMock.Setup(h => h.VerifyPassword("HASH_ATUAL", "Mesma@123")).Returns(true);

        var (sucesso, mensagem, stamp) = await _service.AlterarSenhaAsync(5, new AlterarSenhaDTO
        {
            SenhaAtual = "Mesma@123",
            NovaSenha = "Mesma@123",
            ConfirmarNovaSenha = "Mesma@123"
        });

        Assert.False(sucesso);
        Assert.Contains("não pode ser igual", mensagem);
        Assert.Null(stamp);
    }

    [Fact]
    public async Task SolicitarRecuperacaoSenhaAsync_EmailInexistente_DeveRetornarMensagemNeutra()
    {
        _repoMock.Setup(r => r.ObterPorEmailAsync("desconhecido@x.com")).ReturnsAsync((Usuarios?)null);

        var (sucesso, mensagem) = await _service.SolicitarRecuperacaoSenhaAsync(
            new RecuperarSenhaDTO { Email = "desconhecido@x.com" }, null, null);

        Assert.True(sucesso);
        Assert.Contains("Se o e-mail informado estiver cadastrado", mensagem);
        _repoMock.Verify(r => r.SalvarTokenRecuperacaoAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Never);
    }

    [Fact]
    public async Task RedefinirSenhaAsync_ComTokenValidoENaoExpirado_DeveAtualizarSenha()
    {
        const string tokenBruto = "meu-token-secreto-123";
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tokenBruto))).ToLower();

        var user = new Usuarios
        {
            ID_Usuario = 8,
            EmpresaId = 1,
            Email = "u@x.com",
            Ativo = true,
            TokenRecuperacao = tokenHash,
            TokenRecuperacaoExpiracao = DateTime.UtcNow.AddMinutes(15)
        };

        _repoMock.Setup(r => r.ObterPorEmailAsync("u@x.com")).ReturnsAsync(user);
        _hasherMock.Setup(h => h.HashPassword("Nova@1234")).Returns("NOVO_HASH");

        var (sucesso, mensagem) = await _service.RedefinirSenhaAsync(new RedefinirSenhaDTO
        {
            Email = "u@x.com",
            Token = tokenBruto,
            NovaSenha = "Nova@1234",
            ConfirmarNovaSenha = "Nova@1234"
        }, null, null);

        Assert.True(sucesso);
        Assert.Contains("redefinida com sucesso", mensagem);
        _repoMock.Verify(r => r.AtualizarSenhaAsync(8, "NOVO_HASH"), Times.Once);
    }

    [Fact]
    public async Task RedefinirSenhaAsync_ComTokenExpirado_DeveLimparTokenERetornarErro()
    {
        const string tokenBruto = "token-expirado";
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tokenBruto))).ToLower();

        var user = new Usuarios
        {
            ID_Usuario = 8,
            EmpresaId = 1,
            Email = "u@x.com",
            Ativo = true,
            TokenRecuperacao = tokenHash,
            TokenRecuperacaoExpiracao = DateTime.UtcNow.AddMinutes(-5)
        };

        _repoMock.Setup(r => r.ObterPorEmailAsync("u@x.com")).ReturnsAsync(user);

        var (sucesso, mensagem) = await _service.RedefinirSenhaAsync(new RedefinirSenhaDTO
        {
            Email = "u@x.com",
            Token = tokenBruto,
            NovaSenha = "Nova@1234",
            ConfirmarNovaSenha = "Nova@1234"
        }, null, null);

        Assert.False(sucesso);
        Assert.Contains("expir", mensagem, StringComparison.OrdinalIgnoreCase);
        _repoMock.Verify(r => r.LimparTokenRecuperacaoAsync(8), Times.Once);
        _repoMock.Verify(r => r.AtualizarSenhaAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RegistrarLogoutAsync_ComUsuarioId_DeveRotacionarSecurityStampERegistrarAuditoria()
    {
        _repoMock.Setup(r => r.ObterPorIdComPermissoesAsync(12, true))
            .ReturnsAsync(new Usuarios { ID_Usuario = 12, EmpresaId = 3 });

        await _service.RegistrarLogoutAsync(12, "user@x.com", "127.0.0.1", "Agent");

        _repoMock.Verify(r => r.RotacionarSecurityStampAsync(12), Times.Once);
        _repoMock.Verify(r => r.RegistrarLogAcessoAsync(12, 3, "user@x.com", true, "Logout realizado.", "127.0.0.1", "Agent"), Times.Once);
    }
}
