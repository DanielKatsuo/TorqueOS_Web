using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class ClientesRepository(DataContext context) : BaseRepository<Clientes>(context), IClientesRepository
    {
        private readonly DataContext _context = context;

        public async Task<IEnumerable<Clientes>> GetClientesForGrid(int pagina, int tamanhoPagina)
        {
            try
            {
                var query = _context.Cliente.AsNoTracking();
                var retorno = await query.OrderBy(p => p.ID_Cliente)
                               .Skip((pagina - 1) * tamanhoPagina)
                               .Take(tamanhoPagina)
                               .ToListAsync();
                return retorno;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter clientes para grid: {ex.Message}", ex);
            }
        }

        public async Task<int> GetTotalClientes()
        {
            try
            {
                var query = _context.Cliente.AsNoTracking();
                var totalRegistros = await query.CountAsync();
                return totalRegistros;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao contar clientes: {ex.Message}", ex);
            }
        }
    }
}
