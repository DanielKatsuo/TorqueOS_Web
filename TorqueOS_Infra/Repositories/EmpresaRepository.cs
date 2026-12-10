using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class EmpresaRepository(DataContext context) : IEmpresaRepository
    {
        private readonly DataContext _context = context;

        public async Task<Empresa?> ObterPorIdAsync(int empresaId)
        {
            return await _context.Empresa
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == empresaId);
        }

        public async Task<Empresa> AtualizarAsync(Empresa empresa)
        {
            _context.Empresa.Update(empresa);
            await _context.SaveChangesAsync();
            return empresa;
        }
    }
}
