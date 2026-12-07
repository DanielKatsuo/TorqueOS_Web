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

                pagina = Math.Max(1, pagina);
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
        public async Task<bool> ClienteExiste(string nome, string contato)
        {
            try
            {
                var termNome = nome?.ToLower().Trim();
                var termContato = contato?.ToLower().Trim();
                var existe = await _context.Cliente.AnyAsync(c => c.Nome.ToLower() == termNome && c.Contato.ToLower() == termContato);
                return existe;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao verificar existência do cliente: {ex.Message}", ex);
            }
        }

        public async Task<(int veiculosCount, int servicosCount)> ObterContagemParaExclusao(int id)
        {
            try
            {
                var veiculosCount = await _context.Veiculo.CountAsync(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == id);
                var servicosCount = await _context.Servico.CountAsync(s => s.ID_Cliente != null && s.ID_Cliente.ID_Cliente == id);
                return (veiculosCount, servicosCount);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter contagens para exclusão: {ex.Message}", ex);
            }
        }

        public async Task ExcluirCliente(int id)
        {
            try
            {
                var cliente = await _context.Cliente.FindAsync(id);
                if (cliente != null)
                {
                    // Remove itens de serviço antes dos serviços para respeitar FK_ItemServico_Servico
                    var servicos = await _context.Servico.Where(s => s.ID_Cliente != null && s.ID_Cliente.ID_Cliente == id).ToListAsync();
                    var servicoIds = servicos.Select(s => s.ID_Servico).ToList();
                    if (servicoIds.Count > 0)
                    {
                        var itens = await _context.ItemServico
                            .Where(i => i.ID_Servico != null && servicoIds.Contains(i.ID_Servico.ID_Servico))
                            .ToListAsync();
                        _context.ItemServico.RemoveRange(itens);
                    }
                    _context.Servico.RemoveRange(servicos);

                    var veiculos = await _context.Veiculo.Where(v => v.ID_Cliente != null && v.ID_Cliente.ID_Cliente == id).ToListAsync();
                    _context.Veiculo.RemoveRange(veiculos);

                    _context.Cliente.Remove(cliente);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao excluir cliente: {ex.Message}", ex);
            }
        }
    }
}
