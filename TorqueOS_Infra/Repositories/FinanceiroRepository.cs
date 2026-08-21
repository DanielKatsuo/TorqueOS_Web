using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Infra.Data;

namespace TorqueOS_Infra.Repositories
{
    public class FinanceiroRepository(DataContext context) : BaseRepository<LancamentosFinanceiros>(context), IFinanceiroRepository
    {
        private readonly DataContext _context = context;

        public async Task<IEnumerable<LancamentosFinanceiros>> ObterLancamentosPorPeriodo(DateOnly dataInicio, DateOnly dataFim, TipoLancamento? tipo = null, StatusLancamento? status = null)
        {
            var query = _context.LancamentoFinanceiro
                .Include(l => l.Cliente)
                .Include(l => l.Servico)
                    .ThenInclude(s => s.ID_Veiculo)
                .Where(l => l.DataVencimento >= dataInicio && l.DataVencimento <= dataFim);

            if (tipo.HasValue)
            {
                query = query.Where(l => l.Tipo == tipo.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(l => l.Status == status.Value);
            }

            return await query.OrderByDescending(l => l.DataVencimento).ThenByDescending(l => l.ID_Lancamento).ToListAsync();
        }

        public async Task<LancamentosFinanceiros?> ObterPorIdCompleto(int id)
        {
            return await _context.LancamentoFinanceiro
                .Include(l => l.Cliente)
                .Include(l => l.Servico)
                    .ThenInclude(s => s.ID_Veiculo)
                .FirstOrDefaultAsync(l => l.ID_Lancamento == id);
        }

        public async Task<LancamentosFinanceiros?> ObterPorServicoId(int idServico)
        {
            return await _context.LancamentoFinanceiro
                .FirstOrDefaultAsync(l => l.ID_Servico == idServico);
        }
    }
}