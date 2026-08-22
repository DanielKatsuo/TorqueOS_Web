using System.Collections.Generic;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Pecas;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IPecasService
    {
        Task<Pecas> CadastrarPeca(CadastrarPecaDTO dto, int? idUsuario = null);
        Task<bool> AtualizarPeca(int id, EditarPecaDTO dto);
        Task<bool> ExcluirPeca(int id);
        Task<Pecas?> ObterPorId(int id);
        Task<IEnumerable<Pecas>> ObterTodas(string? termoPesquisa = null, string? categoria = null, bool apenasAbaixoDoMinimo = false);
        Task<bool> MovimentarEstoque(MovimentarEstoqueDTO dto);
        Task<IEnumerable<HistoricoMovimentacaoDTO>> ObterHistorico(int idPeca);
        Task<IEnumerable<Pecas>> ObterParaAutocomplete(string? termo);
        Task<bool> DebitarPecaPorServico(int idPeca, decimal quantidade, int idServico, int? idUsuario = null);
        Task<bool> EstornarPecaPorServico(int idPeca, decimal quantidade, int idServico, int? idUsuario = null);
    }
}
