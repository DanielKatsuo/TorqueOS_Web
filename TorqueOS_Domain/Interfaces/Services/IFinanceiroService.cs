using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Financeiro;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.Interfaces.Services
{
    public interface IFinanceiroService
    {
        Task<LancamentosFinanceiros> CadastrarLancamento(CadastrarLancamentoDTO dto);
        Task<bool> DarBaixaLancamento(BaixaLancamentoDTO dto);
        Task<bool> ExcluirLancamento(int id);
        Task<LancamentosFinanceiros?> ObterPorId(int id);
        Task<LancamentosFinanceiros> GerarReceitaDeServico(int idServico, decimal valorTotal, FormaPagamento formaPagamento = FormaPagamento.Pix, DateOnly? dataPagamento = null);
        Task<bool> AtualizarLancamento(int id, CadastrarLancamentoDTO dto);
        Task SincronizarStatusServicoFinanceiro(int idServico, StatusServico novoStatus, decimal valorTotal, DateOnly? dataSaida = null, int? idCliente = null);
        Task SincronizarValorServicoFinanceiro(int idServico, decimal novoValorTotal);
        Task RemoverLancamentoPorServico(int idServico);
    }
}