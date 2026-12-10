using System.Collections.Generic;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Usuarios;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IGestaoUsuariosService
    {
        Task<List<UsuarioListaDTO>> ListarUsuariosAsync();
        Task<UsuarioListaDTO?> ObterPorIdAsync(int id);
        Task<(bool Sucesso, string? Mensagem)> CriarUsuarioAsync(CriarUsuarioEmpresaDTO dto);
        Task<(bool Sucesso, string? Mensagem)> EditarUsuarioAsync(EditarUsuarioEmpresaDTO dto, int usuarioLogadoId);
        Task<(bool Sucesso, string? Mensagem)> RedefinirSenhaAsync(RedefinirSenhaUsuarioEmpresaDTO dto, int usuarioLogadoId);
    }
}
