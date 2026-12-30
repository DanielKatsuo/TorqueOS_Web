using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Financeiro;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Services.Services
{
    public class FinanceiroService(IFinanceiroRepository financeiroRepository) : IFinanceiroService
    {
        private readonly IFinanceiroRepository _financeiroRepository = financeiroRepository;

        public async Task<LancamentosFinanceiros> CadastrarLancamento(CadastrarLancamentoDTO dto)
        {
            var status = dto.Status;
            if (dto.DataPagamento.HasValue && status == StatusLancamento.Pendente)
            {
                status = StatusLancamento.Pago;
            }
            else if (!dto.DataPagamento.HasValue && dto.DataVencimento < DateOnly.FromDateTime(DateTime.Now))
            {
                status = StatusLancamento.Atrasado;
            }

            var lancamento = new LancamentosFinanceiros
            {
                Tipo = dto.Tipo,
                Descricao = dto.Descricao.Trim(),
                Valor = dto.Valor,
                DataVencimento = dto.DataVencimento,
                DataPagamento = dto.DataPagamento,
                Status = status,
                FormaPagamento = dto.FormaPagamento,
                Categoria = dto.Categoria?.Trim() ?? (dto.Tipo == TipoLancamento.Receita ? "Serviços / Mão de Obra" : "Despesas Gerais"),
                ID_Servico = dto.ID_Servico,
                ID_Cliente = dto.ID_Cliente,
                ID_MovimentacaoEstoque = dto.ID_MovimentacaoEstoque,
                Observacoes = dto.Observacoes?.Trim(),
                DataCadastro = DateTime.Now
            };

            return await _financeiroRepository.AddEntity(lancamento);
        }

        public async Task<bool> DarBaixaLancamento(BaixaLancamentoDTO dto)
        {
            var lancamento = await _financeiroRepository.GetById(dto.ID_Lancamento);
            if (lancamento == null) return false;

            lancamento.DataPagamento = dto.DataPagamento;
            lancamento.FormaPagamento = dto.FormaPagamento;
            lancamento.Status = StatusLancamento.Pago;

            await _financeiroRepository.Update(lancamento);
            return true;
        }

        public async Task<bool> AtualizarLancamento(int id, CadastrarLancamentoDTO dto)
        {
            var lancamento = await _financeiroRepository.GetById(id);
            if (lancamento == null) return false;

            lancamento.Tipo = dto.Tipo;
            lancamento.Descricao = dto.Descricao.Trim();
            lancamento.Valor = dto.Valor;
            lancamento.DataVencimento = dto.DataVencimento;
            lancamento.DataPagamento = dto.DataPagamento;
            lancamento.FormaPagamento = dto.FormaPagamento;
            lancamento.Categoria = dto.Categoria?.Trim() ?? lancamento.Categoria;
            lancamento.ID_Cliente = dto.ID_Cliente;
            lancamento.Observacoes = dto.Observacoes?.Trim();

            if (dto.DataPagamento.HasValue)
            {
                lancamento.Status = StatusLancamento.Pago;
            }
            else if (dto.DataVencimento < DateOnly.FromDateTime(DateTime.Now))
            {
                lancamento.Status = StatusLancamento.Atrasado;
            }
            else
            {
                lancamento.Status = StatusLancamento.Pendente;
            }

            await _financeiroRepository.Update(lancamento);
            return true;
        }

        public async Task<bool> ExcluirLancamento(int id)
        {
            var lancamento = await _financeiroRepository.GetById(id);
            if (lancamento == null) return false;

            await _financeiroRepository.Delete(id);
            return true;
        }

        public async Task<LancamentosFinanceiros?> ObterPorId(int id)
        {
            return await _financeiroRepository.ObterPorIdCompleto(id);
        }

        public async Task<LancamentosFinanceiros> GerarReceitaDeServico(int idServico, decimal valorTotal, FormaPagamento formaPagamento = FormaPagamento.Pix, DateOnly? dataPagamento = null)
        {
            var existente = await _financeiroRepository.ObterPorServicoId(idServico);
            if (existente != null)
            {
                existente.Valor = valorTotal;
                if (dataPagamento.HasValue)
                {
                    existente.DataPagamento = dataPagamento;
                    existente.Status = StatusLancamento.Pago;
                }
                existente.FormaPagamento = formaPagamento;
                await _financeiroRepository.Update(existente);
                return existente;
            }

            var hoje = DateOnly.FromDateTime(DateTime.Now);
            var lancamento = new LancamentosFinanceiros
            {
                Tipo = TipoLancamento.Receita,
                Descricao = $"Ordem de Serviço #{idServico:D5}",
                Valor = valorTotal,
                DataVencimento = hoje,
                DataPagamento = dataPagamento ?? hoje,
                Status = dataPagamento.HasValue ? StatusLancamento.Pago : StatusLancamento.Pendente,
                FormaPagamento = formaPagamento,
                Categoria = "Serviços / Mão de Obra e Peças",
                ID_Servico = idServico,
                Observacoes = "Gerado automaticamente pela conclusão da O.S.",
                DataCadastro = DateTime.Now
            };

            return await _financeiroRepository.AddEntity(lancamento);
        }

        public async Task SincronizarStatusServicoFinanceiro(int idServico, StatusServico novoStatus, decimal valorTotal, DateOnly? dataSaida = null, int? idCliente = null)
        {
            var lancamento = await _financeiroRepository.ObterPorServicoId(idServico);

            if (novoStatus == StatusServico.Concluido)
            {
                var hoje = DateOnly.FromDateTime(DateTime.Now);
                var dtPagamento = dataSaida ?? hoje;

                if (lancamento != null)
                {
                    lancamento.Valor = valorTotal;
                    lancamento.DataVencimento = dtPagamento;
                    lancamento.DataPagamento = dtPagamento;
                    lancamento.Status = StatusLancamento.Pago;
                    if (idCliente.HasValue) lancamento.ID_Cliente = idCliente.Value;
                    await _financeiroRepository.Update(lancamento);
                }
                else if (valorTotal > 0)
                {
                    var novo = new LancamentosFinanceiros
                    {
                        Tipo = TipoLancamento.Receita,
                        Descricao = $"Ordem de Serviço #{idServico:D5}",
                        Valor = valorTotal,
                        DataVencimento = dtPagamento,
                        DataPagamento = dtPagamento,
                        Status = StatusLancamento.Pago,
                        FormaPagamento = FormaPagamento.Pix,
                        Categoria = "Serviços / Mão de Obra e Peças",
                        ID_Servico = idServico,
                        ID_Cliente = idCliente,
                        Observacoes = "Gerado automaticamente pela conclusão da O.S.",
                        DataCadastro = DateTime.Now
                    };
                    await _financeiroRepository.AddEntity(novo);
                }
            }
            else if (novoStatus == StatusServico.Cancelado)
            {
                if (lancamento != null)
                {
                    lancamento.Status = StatusLancamento.Cancelado;
                    await _financeiroRepository.Update(lancamento);
                }
            }
            else // NaFila ou EmAndamento (Reversão / Status incorreto)
            {
                if (lancamento != null)
                {
                    // Remove o lançamento de receita para não distorcer o faturamento de serviços em aberto
                    await _financeiroRepository.Delete(lancamento.ID_Lancamento);
                }
            }
        }

        public async Task SincronizarValorServicoFinanceiro(int idServico, decimal novoValorTotal)
        {
            var lancamento = await _financeiroRepository.ObterPorServicoId(idServico);
            if (lancamento != null)
            {
                lancamento.Valor = novoValorTotal;
                await _financeiroRepository.Update(lancamento);
            }
        }

        public async Task RemoverLancamentoPorServico(int idServico)
        {
            var lancamento = await _financeiroRepository.ObterPorServicoId(idServico);
            if (lancamento != null)
            {
                await _financeiroRepository.Delete(lancamento.ID_Lancamento);
            }
        }
    }
}