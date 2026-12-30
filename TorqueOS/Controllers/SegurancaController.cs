using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TorqueOS.Authorization;
using TorqueOS.Models.Seguranca;
using TorqueOS_Domain.DTOs.Seguranca;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    public class SegurancaController(
        ISegurancaService segurancaService,
        DataContext context,
        IPasswordHasherService passwordHasher,
        ILogger<SegurancaController> logger) : Controller
    {
        private readonly ISegurancaService _segurancaService = segurancaService;
        private readonly DataContext _context = context;
        private readonly IPasswordHasherService _passwordHasher = passwordHasher;
        private readonly ILogger<SegurancaController> _logger = logger;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirecionarParaPrimeiroModuloPermitido(User);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var dto = new LoginDTO
            {
                Email = model.Email,
                Senha = model.Senha,
                LembrarMe = model.LembrarMe,
                ReturnUrl = returnUrl
            };

            var (sucesso, mensagem, usuario) = await _segurancaService.AutenticarAsync(dto, ipAddress, userAgent);

            if (!sucesso || usuario == null)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "E-mail ou senha inválidos.");
                return View(model);
            }

            await EmitirCookieAutenticacaoAsync(usuario, model.LembrarMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirecionarParaPrimeiroModuloPermitido(usuario.IsDono, usuario.ModulosPermitidos);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginDemo()
        {
            try
            {
                var usuarioDemo = await DbInitializer.GarantirAmbienteDemoAsync(_context, _passwordHasher, _logger);

                var dto = new UsuarioAutenticadoDTO
                {
                    IdUsuario = usuarioDemo.ID_Usuario,
                    EmpresaId = usuarioDemo.EmpresaId,
                    NomeEmpresa = usuarioDemo.Empresa?.NomeFantasia ?? DbInitializer.DemoEmpresaNome,
                    Nome = usuarioDemo.Nome ?? "Visitante Demo",
                    Email = usuarioDemo.Email ?? DbInitializer.DemoEmail,
                    Perfil = usuarioDemo.Perfil,
                    IsDono = usuarioDemo.IsDono,
                    SecurityStamp = usuarioDemo.SecurityStamp ?? Guid.NewGuid().ToString("N"),
                    ModulosPermitidos = ModuloSistemaHelper.Todos.ToList()
                };

                await EmitirCookieAutenticacaoAsync(dto, lembrarMe: false);
                TempData["Sucesso"] = "Você entrou no ambiente de demonstração com dados fictícios. Fique à vontade para explorar!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao iniciar sessão de demonstração.");
                TempData["Erro"] = "Não foi possível iniciar o acesso demo no momento. Tente novamente.";
                return RedirectToAction("Login", "Seguranca");
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? usuarioId = int.TryParse(usuarioIdClaim, out int id) ? id : null;
            var email = User.FindFirstValue(ClaimTypes.Email);
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            await _segurancaService.RegistrarLogoutAsync(usuarioId, email, ipAddress, userAgent);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Seguranca");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Cadastrar()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirecionarParaPrimeiroModuloPermitido(User);
            }

            return View(new CadastrarUsuarioViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var dto = new CadastrarUsuarioDTO
            {
                NomeFantasia = model.NomeFantasia,
                CNPJ = model.CNPJ,
                TelefoneEmpresa = model.TelefoneEmpresa,
                EnderecoEmpresa = model.EnderecoEmpresa,
                CidadeEmpresa = model.CidadeEmpresa,
                EstadoEmpresa = model.EstadoEmpresa,
                Nome = model.Nome,
                Email = model.Email,
                Senha = model.Senha,
                ConfirmarSenha = model.ConfirmarSenha
            };

            var (sucesso, mensagem, usuario) = await _segurancaService.CadastrarOficinaAsync(dto, ipAddress, userAgent);

            if (!sucesso || usuario == null)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "Não foi possível concluir o cadastro.");
                return View(model);
            }

            await EmitirCookieAutenticacaoAsync(usuario, lembrarMe: false);
            TempData["Sucesso"] = mensagem ?? "Oficina cadastrada com sucesso! Bem-vindo ao TorqueOS.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [Authorize]
        public IActionResult AlterarSenha()
        {
            ViewData["Title"] = "Segurança";
            ViewData["Subtitle"] = "Alteração de Senha";
            return View(new AlterarSenhaViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlterarSenha(AlterarSenhaViewModel model)
        {
            ViewData["Title"] = "Segurança";
            ViewData["Subtitle"] = "Alteração de Senha";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(usuarioIdClaim) || !int.TryParse(usuarioIdClaim, out int usuarioId))
            {
                return RedirectToAction("Login", "Seguranca");
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var dto = new AlterarSenhaDTO
            {
                SenhaAtual = model.SenhaAtual,
                NovaSenha = model.NovaSenha,
                ConfirmarNovaSenha = model.ConfirmarNovaSenha
            };

            var (sucesso, mensagem, novoSecurityStamp) = await _segurancaService.AlterarSenhaAsync(usuarioId, dto, ipAddress, userAgent);

            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "Erro ao alterar a senha.");
                return View(model);
            }

            // Reemite o cookie atual preservando EmpresaId, IsDono e Módulos com o novo SecurityStamp
            if (!string.IsNullOrEmpty(novoSecurityStamp))
            {
                var modulosAtuais = User.FindAll(TorqueClaimTypes.Modulo)
                    .Select(c => Enum.TryParse<ModuloSistema>(c.Value, out var m) ? (ModuloSistema?)m : null)
                    .Where(m => m.HasValue)
                    .Select(m => m!.Value)
                    .ToList();

                var dtoAtualizado = new UsuarioAutenticadoDTO
                {
                    IdUsuario = usuarioId,
                    EmpresaId = User.ObterEmpresaId() ?? 0,
                    NomeEmpresa = User.ObterNomeEmpresa(),
                    Nome = User.FindFirstValue(ClaimTypes.Name) ?? "Usuário",
                    Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                    Perfil = User.FindFirstValue(ClaimTypes.Role) ?? "Operador",
                    IsDono = User.EhDono(),
                    SecurityStamp = novoSecurityStamp,
                    ModulosPermitidos = modulosAtuais
                };

                await EmitirCookieAutenticacaoAsync(dtoAtualizado, lembrarMe: false);
            }

            ViewBag.MensagemSucesso = "Sua senha foi alterada com sucesso e as demais sessões foram encerradas.";
            return View(new AlterarSenhaViewModel());
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult EsqueciSenha()
        {
            return View(new EsqueciSenhaViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EsqueciSenha(EsqueciSenhaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var dto = new RecuperarSenhaDTO { Email = model.Email };
            var (_, mensagem) = await _segurancaService.SolicitarRecuperacaoSenhaAsync(dto, ipAddress, userAgent);

            ViewBag.MensagemInfo = mensagem;
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult RedefinirSenha(string? token = null, string? email = null)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Seguranca");
            }

            Response.Headers["Referrer-Policy"] = "no-referrer";
            return View(new RedefinirSenhaViewModel { Token = token, Email = email });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedefinirSenha(RedefinirSenhaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers.UserAgent.ToString();

            var dto = new RedefinirSenhaDTO
            {
                Token = model.Token,
                Email = model.Email,
                NovaSenha = model.NovaSenha,
                ConfirmarNovaSenha = model.ConfirmarNovaSenha
            };

            var (sucesso, mensagem) = await _segurancaService.RedefinirSenhaAsync(dto, ipAddress, userAgent);

            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "Erro ao redefinir a senha.");
                return View(model);
            }

            TempData["Sucesso"] = "Sua senha foi redefinida com sucesso! Faça login com a nova senha.";
            return RedirectToAction("Login", "Seguranca");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AcessoNegado()
        {
            ViewData["Title"] = "Acesso Negado";
            return View();
        }

        private async Task EmitirCookieAutenticacaoAsync(UsuarioAutenticadoDTO usuario, bool lembrarMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new(ClaimTypes.Name, usuario.Nome),
                new(ClaimTypes.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.IsDono ? "Admin" : usuario.Perfil),
                new(TorqueClaimTypes.EmpresaId, usuario.EmpresaId.ToString()),
                new(TorqueClaimTypes.NomeEmpresa, usuario.NomeEmpresa ?? "TorqueOS"),
                new(TorqueClaimTypes.IsDono, usuario.IsDono ? "true" : "false"),
                new(TorqueClaimTypes.SecurityStamp, usuario.SecurityStamp)
            };

            var modulos = usuario.IsDono
                ? ModuloSistemaHelper.Todos
                : (IReadOnlyCollection<ModuloSistema>)(usuario.ModulosPermitidos ?? new List<ModuloSistema>());

            foreach (var modulo in modulos.Distinct())
            {
                claims.Add(new Claim(TorqueClaimTypes.Modulo, modulo.ToString()));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = lembrarMe,
                ExpiresUtc = lembrarMe
                    ? DateTimeOffset.UtcNow.AddDays(7)
                    : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        private IActionResult RedirecionarParaPrimeiroModuloPermitido(ClaimsPrincipal user)
        {
            if (user.TemAcessoModulo(ModuloSistema.Dashboard)) return RedirectToAction("Index", "Home");
            if (user.TemAcessoModulo(ModuloSistema.OrdensServico)) return RedirectToAction("Index", "Servicos");
            if (user.TemAcessoModulo(ModuloSistema.Clientes)) return RedirectToAction("Index", "Clientes");
            if (user.TemAcessoModulo(ModuloSistema.Veiculos)) return RedirectToAction("Index", "Veiculos");
            if (user.TemAcessoModulo(ModuloSistema.Estoque)) return RedirectToAction("Index", "Estoque");
            if (user.TemAcessoModulo(ModuloSistema.Financeiro)) return RedirectToAction("Index", "Financeiro");
            if (user.TemAcessoModulo(ModuloSistema.Usuarios)) return RedirectToAction("Index", "Usuarios");
            if (user.TemAcessoModulo(ModuloSistema.PerfilEmpresa)) return RedirectToAction("Index", "Empresa");
            return RedirectToAction("AlterarSenha", "Seguranca");
        }

        private IActionResult RedirecionarParaPrimeiroModuloPermitido(bool isDono, IEnumerable<ModuloSistema> modulos)
        {
            if (isDono) return RedirectToAction("Index", "Home");
            var set = modulos.ToHashSet();
            if (set.Contains(ModuloSistema.Dashboard)) return RedirectToAction("Index", "Home");
            if (set.Contains(ModuloSistema.OrdensServico)) return RedirectToAction("Index", "Servicos");
            if (set.Contains(ModuloSistema.Clientes)) return RedirectToAction("Index", "Clientes");
            if (set.Contains(ModuloSistema.Veiculos)) return RedirectToAction("Index", "Veiculos");
            if (set.Contains(ModuloSistema.Estoque)) return RedirectToAction("Index", "Estoque");
            if (set.Contains(ModuloSistema.Financeiro)) return RedirectToAction("Index", "Financeiro");
            if (set.Contains(ModuloSistema.Usuarios)) return RedirectToAction("Index", "Usuarios");
            if (set.Contains(ModuloSistema.PerfilEmpresa)) return RedirectToAction("Index", "Empresa");
            return RedirectToAction("AlterarSenha", "Seguranca");
        }
    }
}
