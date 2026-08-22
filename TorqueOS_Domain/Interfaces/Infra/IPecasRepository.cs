using System.Collections.Generic;
using System.Threading.Tasks;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Infra
{
    public interface IPecasRepository : IBaseRepository<Pecas>
    {
        Task<IEnumerable<Pecas>> ObterTodasAtivas();
        Task<Pecas?> ObterPorSku(string sku);
        Task<IEnumerable<Pecas>> ObterComEstoqueBaixo();
        Task<IEnumerable<MovimentacoesEstoque>> ObterHistoricoPorPeca(int idPeca);
        Task<IEnumerable<MovimentacoesEstoque>> ObterUltimasMovimentacoes(int limite = 50);
        Task AdicionarMovimentacao(MovimentacoesEstoque movimentacao);
    }
}
