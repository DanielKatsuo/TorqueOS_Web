using System.Threading.Tasks;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Infra
{
    public interface IEmpresaRepository
    {
        Task<Empresa?> ObterPorIdAsync(int empresaId);
        Task<Empresa> AtualizarAsync(Empresa empresa);
    }
}
