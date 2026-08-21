using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Infra
{
    public interface IFinanceiroRepository : IBaseRepository<LancamentosFinanceiros>
    {
        Task<IEnumerable<LancamentosFinanceiros>> ObterLancamentosPorPeriodo(DateOnly dataInicio, DateOnly dataFim, TipoLancamento? tipo = null, StatusLancamento? status = null);
        Task<LancamentosFinanceiros?> ObterPorIdCompleto(int id);
        Task<LancamentosFinanceiros?> ObterPorServicoId(int idServico);
    }
}