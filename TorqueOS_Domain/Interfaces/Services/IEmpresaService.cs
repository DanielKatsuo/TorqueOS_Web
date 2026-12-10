using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Empresa;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IEmpresaService
    {
        Task<EmpresaPerfilDTO?> ObterEmpresaAtualAsync();
        Task<(bool Sucesso, string? Mensagem)> AtualizarPerfilAsync(EmpresaPerfilDTO dto);
    }
}
