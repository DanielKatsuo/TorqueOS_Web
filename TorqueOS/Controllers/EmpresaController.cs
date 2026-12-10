using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Empresa;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:PerfilEmpresa")]
    public class EmpresaController(IEmpresaService empresaService) : Controller
    {
        private readonly IEmpresaService _empresaService = empresaService;
        private static readonly string[] ExtensoesPermitidas = [".png", ".jpg", ".jpeg", ".webp", ".svg"];
        private const long TamanhoMaximoLogoBytes = 2 * 1024 * 1024; // 2 MB

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Perfil da Empresa";
            ViewData["Subtitle"] = "Dados cadastrais, identidade visual e termo de garantia padrão";

            var empresa = await _empresaService.ObterEmpresaAtualAsync();
            if (empresa == null)
            {
                return NotFound();
            }

            return View(empresa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(EmpresaPerfilDTO model, IFormFile? logoArquivo, bool removerLogo = false)
        {
            ViewData["Title"] = "Perfil da Empresa";
            ViewData["Subtitle"] = "Dados cadastrais, identidade visual e termo de garantia padrão";

            var empresaAtual = await _empresaService.ObterEmpresaAtualAsync();
            if (empresaAtual == null) return NotFound();

            if (removerLogo)
            {
                model.LogoUrl = string.Empty;
            }
            else if (logoArquivo != null && logoArquivo.Length > 0)
            {
                if (logoArquivo.Length > TamanhoMaximoLogoBytes)
                {
                    ModelState.AddModelError("LogoUrl", "O arquivo de logo deve ter no máximo 2 MB.");
                }
                else
                {
                    var ext = Path.GetExtension(logoArquivo.FileName).ToLowerInvariant();
                    if (!ExtensoesPermitidas.Contains(ext))
                    {
                        ModelState.AddModelError("LogoUrl", "Formato inválido. Envie PNG, JPG, WEBP ou SVG.");
                    }
                    else
                    {
                        var mime = ext switch
                        {
                            ".png" => "image/png",
                            ".jpg" or ".jpeg" => "image/jpeg",
                            ".webp" => "image/webp",
                            ".svg" => "image/svg+xml",
                            _ => "image/png"
                        };

                        using var ms = new MemoryStream();
                        await logoArquivo.CopyToAsync(ms);
                        var base64 = Convert.ToBase64String(ms.ToArray());
                        model.LogoUrl = $"data:{mime};base64,{base64}";
                    }
                }
            }
            else
            {
                model.LogoUrl = empresaAtual.LogoUrl;
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (sucesso, mensagem) = await _empresaService.AtualizarPerfilAsync(model);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, mensagem ?? "Erro ao salvar dados da empresa.");
                return View(model);
            }

            TempData["Sucesso"] = mensagem ?? "Perfil da empresa atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
