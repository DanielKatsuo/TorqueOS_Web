using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class PecasRepository(DataContext context) : BaseRepository<Pecas>(context), IPecasRepository
    {
        private readonly DataContext _context = context;

        public async Task<IEnumerable<Pecas>> ObterTodasAtivas()
        {
            return await _context.Peca
                .Where(p => p.Ativo)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task<Pecas?> ObterPorSku(string sku)
        {
            return await _context.Peca
                .FirstOrDefaultAsync(p => p.CodigoSKU.ToLower() == sku.ToLower());
        }

        public async Task<IEnumerable<Pecas>> ObterComEstoqueBaixo()
        {
            return await _context.Peca
                .Where(p => p.Ativo && p.QuantidadeAtual <= p.QuantidadeMinima)
                .OrderBy(p => p.QuantidadeAtual)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimentacoesEstoque>> ObterHistoricoPorPeca(int idPeca)
        {
            return await _context.MovimentacaoEstoque
                .Include(m => m.Peca)
                .Include(m => m.Servico)
                .Include(m => m.Usuario)
                .Where(m => m.ID_Peca == idPeca)
                .OrderByDescending(m => m.DataMovimentacao)
                .ToListAsync();
        }

        public async Task<IEnumerable<MovimentacoesEstoque>> ObterUltimasMovimentacoes(int limite = 50)
        {
            return await _context.MovimentacaoEstoque
                .Include(m => m.Peca)
                .Include(m => m.Servico)
                .Include(m => m.Usuario)
                .OrderByDescending(m => m.DataMovimentacao)
                .Take(limite)
                .ToListAsync();
        }

        public async Task AdicionarMovimentacao(MovimentacoesEstoque movimentacao)
        {
            await _context.MovimentacaoEstoque.AddAsync(movimentacao);
            await _context.SaveChangesAsync();
        }
    }
}
