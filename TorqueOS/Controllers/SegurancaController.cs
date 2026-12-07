using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using TorqueOS.Models.Seguranca;
using TorqueOS_Domain.DTOs.Seguranca;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Controllers
{
    public class SegurancaController(ISegurancaService segurancaService) : Controller
    {
        private readonly ISegurancaService _segurancaService = segurancaService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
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

            await EmitirCookieAutenticacaoAsync(usuario.IdUsuario, usuario.Nome, usuario.Email, usuario.Perfil, usuario.SecurityStamp, model.LembrarMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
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
            return RedirectToAction("Login", "Seguranca");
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

            // Reemite o cookie atual com o novo SecurityStamp (demais sessões ficam imediatamente revogadas)
            if (!string.IsNullOrEmpty(novoSecurityStamp))
            {
                await EmitirCookieAutenticacaoAsync(
                    usuarioId,
                    User.FindFirstValue(ClaimTypes.Name) ?? "Usuário",
                    User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                    User.FindFirstValue(ClaimTypes.Role) ?? "Operador",
                    novoSecurityStamp,
                    lembrarMe: false);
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

        private async Task EmitirCookieAutenticacaoAsync(
            int usuarioId,
            string nome,
            string email,
            string perfil,
            string securityStamp,
            bool lembrarMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                new(ClaimTypes.Name, nome),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Role, perfil),
                new("SecurityStamp", securityStamp)
            };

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
    }
}
