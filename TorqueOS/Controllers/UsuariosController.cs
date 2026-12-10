using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS.Authorization;
using TorqueOS_Domain.DTOs.Usuarios;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:Usuarios")]
    public class UsuariosController(IGestaoUsuariosService gestaoUsuariosService) : Controller
    {
        private readonly IGestaoUsuariosService _gestaoUsuariosService = gestaoUsuariosService;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Usuários e Permissões";
            ViewData["Subtitle"] = "Gerencie colaboradores e o acesso por módulo da sua oficina";

            var usuarios = await _gestaoUsuariosService.ListarUsuariosAsync();
            return View(usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> Obter(int id)
        {
            var usuario = await _gestaoUsuariosService.ObterPorIdAsync(id);
            if (usuario == null)
            {
                return NotFound(new { sucesso = false, mensagem = "Usuário não encontrado." });
            }

            return Json(new
            {
                sucesso = true,
                usuario = new
                {
                    usuario.Id,
                    usuario.Nome,
                    usuario.Email,
                    usuario.Ativo,
                    usuario.IsDono,
                    modulos = usuario.ModulosPermitidos.Select(m => (int)m).ToList()
                }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar([FromBody] CriarUsuarioEmpresaDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var erro = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Dados inválidos.";
                return BadRequest(new { sucesso = false, mensagem = erro });
            }

            var (sucesso, mensagem) = await _gestaoUsuariosService.CriarUsuarioAsync(dto);
            if (!sucesso)
            {
                return BadRequest(new { sucesso = false, mensagem });
            }

            return Ok(new { sucesso = true, mensagem });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar([FromBody] EditarUsuarioEmpresaDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var erro = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Dados inválidos.";
                return BadRequest(new { sucesso = false, mensagem = erro });
            }

            var usuarioLogadoId = User.ObterUsuarioId() ?? 0;
            var (sucesso, mensagem) = await _gestaoUsuariosService.EditarUsuarioAsync(dto, usuarioLogadoId);
            if (!sucesso)
            {
                return BadRequest(new { sucesso = false, mensagem });
            }

            return Ok(new { sucesso = true, mensagem });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaUsuarioEmpresaDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var erro = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Senha inválida.";
                return BadRequest(new { sucesso = false, mensagem = erro });
            }

            var usuarioLogadoId = User.ObterUsuarioId() ?? 0;
            var (sucesso, mensagem) = await _gestaoUsuariosService.RedefinirSenhaAsync(dto, usuarioLogadoId);
            if (!sucesso)
            {
                return BadRequest(new { sucesso = false, mensagem });
            }

            return Ok(new { sucesso = true, mensagem });
        }
    }
}
