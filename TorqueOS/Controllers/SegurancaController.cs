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
                ModelState.AddModelError(string.Empty, mensagem ?? "E-mail ou senha incorretos.");
                return View(model);
            }

            // Criar Claims e Autenticar via Cookie
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new(ClaimTypes.Name, usuario.Nome),
                new(ClaimTypes.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.Perfil)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.LembrarMe,
                ExpiresUtc = model.LembrarMe 
                    ? DateTimeOffset.UtcNow.AddDays(14) 
                    : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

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
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Seguranca");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Cadastrar()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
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
                Nome = model.Nome,
                Email = model.Email,
                Senha = model.Senha,
                ConfirmarSenha = model.ConfirmarSenha
            };

            var (sucesso, mensagem) = await _segurancaService.CadastrarUsuarioAsync(dto, ipAddress, userAgent);

            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "Erro ao cadastrar usuário.");
                return View(model);
            }

            TempData["Sucesso"] = "Cadastro realizado com sucesso! Você já pode realizar o login.";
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

            var dto = new AlterarSenhaDTO
            {
                SenhaAtual = model.SenhaAtual,
                NovaSenha = model.NovaSenha,
                ConfirmarNovaSenha = model.ConfirmarNovaSenha
            };

            var (sucesso, mensagem) = await _segurancaService.AlterarSenhaAsync(usuarioId, dto);

            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "Erro ao alterar a senha.");
                return View(model);
            }

            ViewBag.MensagemSucesso = "Sua senha foi alterada com sucesso!";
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
            var (sucesso, mensagem, token) = await _segurancaService.SolicitarRecuperacaoSenhaAsync(dto, ipAddress, userAgent);

            ViewBag.MensagemInfo = mensagem;
            if (!string.IsNullOrEmpty(token))
            {
                ViewBag.TokenGerado = token;
                ViewBag.EmailSolicitado = model.Email;
            }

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
    }
}
