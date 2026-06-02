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

        public async Task<IEnumerable<Clientes>> GetClientesForGrid(int pagina, int tamanhoPagina, string? termoPesquisa)
        {
            try
            {
                var query = _context.Cliente.AsNoTracking();

                if (!string.IsNullOrEmpty(termoPesquisa))
                {
                    var term = termoPesquisa.ToLower();
                    query = query.Where(c => c.Nome.ToLower().Contains(term) || c.Contato.ToLower().Contains(term));
                }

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

        public async Task<int> GetTotalClientes(string? termoPesquisa)
        {
            try
            {
                var query = _context.Cliente.AsNoTracking();

                if (!string.IsNullOrEmpty(termoPesquisa))
                {
                    var term = termoPesquisa.ToLower();
                    query = query.Where(c => c.Nome.ToLower().Contains(term) || c.Contato.ToLower().Contains(term));
                }

                var totalRegistros = await query.CountAsync();
                return totalRegistros;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao contar clientes: {ex.Message}", ex);
            }
        }

        public async Task<bool> UpdateCliente(Clientes dados)
        {
            try
            {
                var query = await _context.Cliente.Where(g => g.ID_Cliente == dados.ID_Cliente).FirstOrDefaultAsync();
                if (query is not null)
                {
                    query.Nome = dados.Nome;
                    query.Contato = dados.Contato;
                    await _context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao atualizar clientes: {ex.Message}", ex);
            }
        }
    }
}
