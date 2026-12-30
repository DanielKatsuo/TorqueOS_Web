using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Moq;
using TorqueOS.Authorization;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Tests.Web;

public class AuthorizationTests
{
    private static ClaimsPrincipal CriarUsuarioAutenticado(params Claim[] claims)
    {
        var identity = new ClaimsIdentity(claims, "Cookies");
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public void EhDono_ComClaimTrueEAutenticado_DeveRetornarTrue()
    {
        var user = CriarUsuarioAutenticado(new Claim(TorqueClaimTypes.IsDono, "true"));

        Assert.True(user.EhDono());
    }

    [Fact]
    public void EhDono_UsuarioNaoAutenticado_DeveRetornarFalse()
    {
        var identity = new ClaimsIdentity([new Claim(TorqueClaimTypes.IsDono, "true")]); // sem authenticationType
        var user = new ClaimsPrincipal(identity);

        Assert.False(user.EhDono());
    }

    [Fact]
    public void TemAcessoModulo_DonoDeveTerAcessoAQualquerModulo()
    {
        var dono = CriarUsuarioAutenticado(new Claim(TorqueClaimTypes.IsDono, "true"));

        Assert.True(dono.TemAcessoModulo(ModuloSistema.Financeiro));
        Assert.True(dono.TemAcessoModulo(ModuloSistema.Usuarios));
    }

    [Fact]
    public void TemAcessoModulo_OperadorDeveAcessarApenasModulosConcedidos()
    {
        var operador = CriarUsuarioAutenticado(
            new Claim(TorqueClaimTypes.IsDono, "false"),
            new Claim(TorqueClaimTypes.Modulo, ModuloSistema.Estoque.ToString()));

        Assert.True(operador.TemAcessoModulo(ModuloSistema.Estoque));
        Assert.False(operador.TemAcessoModulo(ModuloSistema.Financeiro));
    }

    [Fact]
    public void ObterClaims_DeveExtrairEmpresaIdUsuarioIdENomeEmpresa()
    {
        var user = CriarUsuarioAutenticado(
            new Claim(TorqueClaimTypes.EmpresaId, "42"),
            new Claim(ClaimTypes.NameIdentifier, "9"),
            new Claim(TorqueClaimTypes.NomeEmpresa, "Oficina Central"));

        Assert.Equal(42, user.ObterEmpresaId());
        Assert.Equal(9, user.ObterUsuarioId());
        Assert.Equal("Oficina Central", user.ObterNomeEmpresa());
    }

    [Fact]
    public void ObterNomeEmpresa_SemClaim_DeveRetornarFallbackTorqueOS()
    {
        var user = CriarUsuarioAutenticado();

        Assert.Equal("TorqueOS", user.ObterNomeEmpresa());
        Assert.Null(user.ObterEmpresaId());
        Assert.Null(user.ObterUsuarioId());
    }

    [Fact]
    public void HttpTenantProvider_ComClaimValida_DeveRetornarEmpresaId()
    {
        var httpContext = new DefaultHttpContext
        {
            User = CriarUsuarioAutenticado(new Claim(TorqueClaimTypes.EmpresaId, "15"))
        };
        var accessorMock = new Mock<IHttpContextAccessor>();
        accessorMock.Setup(a => a.HttpContext).Returns(httpContext);

        var provider = new HttpTenantProvider(accessorMock.Object);

        Assert.Equal(15, provider.EmpresaId);
        Assert.Equal(15, provider.ObterEmpresaIdObrigatorio());
    }

    [Fact]
    public void HttpTenantProvider_SemTenant_ObterObrigatorioDeveLancarUnauthorizedAccessException()
    {
        var accessorMock = new Mock<IHttpContextAccessor>();
        accessorMock.Setup(a => a.HttpContext).Returns(new DefaultHttpContext());

        var provider = new HttpTenantProvider(accessorMock.Object);

        Assert.Null(provider.EmpresaId);
        Assert.Throws<UnauthorizedAccessException>(() => provider.ObterEmpresaIdObrigatorio());
    }

    [Fact]
    public async Task ModuloAuthorizationHandler_DeveAutorizarQuandoUsuarioPossuiPermissao()
    {
        var requirement = new ModuloRequirement(ModuloSistema.Clientes);
        var user = CriarUsuarioAutenticado(new Claim(TorqueClaimTypes.Modulo, ModuloSistema.Clientes.ToString()));
        var context = new AuthorizationHandlerContext([requirement], user, null);
        var handler = new ModuloAuthorizationHandler();

        await handler.HandleAsync(context);

        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task ModuloAuthorizationHandler_NaoDeveAutorizarQuandoUsuarioNaoPossuiPermissao()
    {
        var requirement = new ModuloRequirement(ModuloSistema.Financeiro);
        var user = CriarUsuarioAutenticado(new Claim(TorqueClaimTypes.Modulo, ModuloSistema.Clientes.ToString()));
        var context = new AuthorizationHandlerContext([requirement], user, null);
        var handler = new ModuloAuthorizationHandler();

        await handler.HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }
}
