using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TorqueOS_Domain.DTOs.Financeiro;
using TorqueOS_Domain.DTOs.Pecas;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;

namespace TorqueOS_Services.Services
{
    public class PecasService(
        IPecasRepository pecasRepository,
        IFinanceiroService? financeiroService = null) : IPecasService
    {
        private readonly IPecasRepository _pecasRepository = pecasRepository;
        private readonly IFinanceiroService? _financeiroService = financeiroService;

        public async Task<Pecas> CadastrarPeca(CadastrarPecaDTO dto, int? idUsuario = null)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("O nome da peça é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.CodigoSKU))
                throw new ArgumentException("O código SKU da peça é obrigatório.");

            var skuExistente = await _pecasRepository.ObterPorSku(dto.CodigoSKU.Trim());
            if (skuExistente != null)
                throw new InvalidOperationException($"Já existe uma peça cadastrada com o SKU '{dto.CodigoSKU}'.");

            var peca = new Pecas
            {
                CodigoSKU = dto.CodigoSKU.Trim().ToUpper(),
                Nome = dto.Nome.Trim(),
                Categoria = string.IsNullOrWhiteSpace(dto.Categoria) ? "Geral" : dto.Categoria.Trim(),
                UnidadeMedida = string.IsNullOrWhiteSpace(dto.UnidadeMedida) ? "UN" : dto.UnidadeMedida.Trim().ToUpper(),
                QuantidadeAtual = dto.QuantidadeAtual < 0 ? 0 : dto.QuantidadeAtual,
                QuantidadeMinima = dto.QuantidadeMinima < 0 ? 0 : dto.QuantidadeMinima,
                PrecoCusto = dto.PrecoCusto < 0 ? 0 : dto.PrecoCusto,
                PrecoVenda = dto.PrecoVenda < 0 ? 0 : dto.PrecoVenda,
                Ativo = true,
                DataCriacao = DateTime.UtcNow
            };

            var pecaSalva = await _pecasRepository.AddEntity(peca);

            // Se cadastrou com estoque inicial maior que zero, registra histórico
            if (pecaSalva.QuantidadeAtual > 0)
            {
                var movInicial = new MovimentacoesEstoque
                {
                    ID_Peca = pecaSalva.ID_Peca,
                    Tipo = TipoMovimentacao.Entrada,
                    Quantidade = pecaSalva.QuantidadeAtual,
                    SaldoAnterior = 0,
                    SaldoPosterior = pecaSalva.QuantidadeAtual,
                    Observacao = "Estoque inicial de cadastro",
                    ID_Usuario = idUsuario,
                    DataMovimentacao = DateTime.UtcNow
                };
                await _pecasRepository.AdicionarMovimentacao(movInicial);

                if (dto.GerarDespesaEstoqueInicial && pecaSalva.PrecoCusto > 0 && _financeiroService != null)
                {
                    var valorTotal = Math.Round(pecaSalva.QuantidadeAtual * pecaSalva.PrecoCusto, 2);
                    if (valorTotal > 0)
                    {
                        var hoje = DateOnly.FromDateTime(DateTime.Now);
                        var vencimento = dto.DataVencimento ?? hoje;
                        await _financeiroService.CadastrarLancamento(new CadastrarLancamentoDTO
                        {
                            Tipo = TipoLancamento.Despesa,
                            Descricao = $"Compra de Estoque Inicial: {pecaSalva.Nome} ({pecaSalva.QuantidadeAtual:0.##} {pecaSalva.UnidadeMedida})",
                            Valor = valorTotal,
                            DataVencimento = vencimento,
                            DataPagamento = dto.JaPago ? hoje : null,
                            Status = dto.JaPago ? StatusLancamento.Pago : StatusLancamento.Pendente,
                            FormaPagamento = dto.FormaPagamento,
                            Categoria = "Compra de Peças / Estoque",
                            ID_MovimentacaoEstoque = movInicial.ID_Movimentacao,
                            Observacoes = $"SKU: {pecaSalva.CodigoSKU} · Estoque inicial ({pecaSalva.QuantidadeAtual:0.##} × R$ {pecaSalva.PrecoCusto:N2})"
                        });
                    }
                }
            }

            return pecaSalva;
        }

        public async Task<bool> AtualizarPeca(int id, EditarPecaDTO dto)
        {
            var peca = await _pecasRepository.GetById(id);
            if (peca == null) return false;

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("O nome da peça é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.CodigoSKU))
                throw new ArgumentException("O código SKU da peça é obrigatório.");

            // Verifica se mudou de SKU e se o novo já existe
            var skuExistente = await _pecasRepository.ObterPorSku(dto.CodigoSKU.Trim());
            if (skuExistente != null && skuExistente.ID_Peca != id)
                throw new InvalidOperationException($"Já existe outra peça com o SKU '{dto.CodigoSKU}'.");

            peca.CodigoSKU = dto.CodigoSKU.Trim().ToUpper();
            peca.Nome = dto.Nome.Trim();
            peca.Categoria = string.IsNullOrWhiteSpace(dto.Categoria) ? "Geral" : dto.Categoria.Trim();
            peca.UnidadeMedida = string.IsNullOrWhiteSpace(dto.UnidadeMedida) ? "UN" : dto.UnidadeMedida.Trim().ToUpper();
            peca.QuantidadeMinima = dto.QuantidadeMinima < 0 ? 0 : dto.QuantidadeMinima;
            peca.PrecoCusto = dto.PrecoCusto < 0 ? 0 : dto.PrecoCusto;
            peca.PrecoVenda = dto.PrecoVenda < 0 ? 0 : dto.PrecoVenda;
            peca.Ativo = dto.Ativo;

            await _pecasRepository.Update(peca);
            return true;
        }

        public async Task<bool> ExcluirPeca(int id)
        {
            var peca = await _pecasRepository.GetById(id);
            if (peca == null) return false;

            // Soft delete para preservar integridade de históricos
            peca.Ativo = false;
            await _pecasRepository.Update(peca);
            return true;
        }

        public async Task<Pecas?> ObterPorId(int id)
        {
            return await _pecasRepository.GetById(id);
        }

        public async Task<IEnumerable<Pecas>> ObterTodas(string? termoPesquisa = null, string? categoria = null, bool apenasAbaixoDoMinimo = false)
        {
            var todas = await _pecasRepository.ObterTodasAtivas();

            if (!string.IsNullOrWhiteSpace(termoPesquisa))
            {
                var termo = termoPesquisa.Trim().ToLower();
                todas = todas.Where(p => p.Nome.ToLower().Contains(termo) || p.CodigoSKU.ToLower().Contains(termo));
            }

            if (!string.IsNullOrWhiteSpace(categoria) && categoria != "Todas")
            {
                todas = todas.Where(p => p.Categoria.Equals(categoria.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (apenasAbaixoDoMinimo)
            {
                todas = todas.Where(p => p.EstaAbaixoDoMinimo);
            }

            return todas.OrderBy(p => p.EstaAbaixoDoMinimo ? 0 : 1).ThenBy(p => p.Nome);
        }

        public async Task<bool> MovimentarEstoque(MovimentarEstoqueDTO dto)
        {
            if (dto.Quantidade <= 0)
                throw new ArgumentException("A quantidade movimentada deve ser maior que zero.");

            var peca = await _pecasRepository.GetById(dto.ID_Peca);
            if (peca == null || !peca.Ativo)
                throw new InvalidOperationException("Peça não encontrada ou inativa.");

            decimal saldoAnterior = peca.QuantidadeAtual;
            decimal saldoPosterior = saldoAnterior;

            switch (dto.Tipo)
            {
                case TipoMovimentacao.Entrada:
                    saldoPosterior = saldoAnterior + dto.Quantidade;
                    if (dto.NovoPrecoCusto.HasValue && dto.NovoPrecoCusto.Value > 0)
                    {
                        peca.PrecoCusto = dto.NovoPrecoCusto.Value;
                    }
                    break;

                case TipoMovimentacao.Saida:
                    if (saldoAnterior < dto.Quantidade)
                    {
                        throw new InvalidOperationException($"Saldo insuficiente em estoque! Saldo disponível: {saldoAnterior} {peca.UnidadeMedida}. Quantidade solicitada: {dto.Quantidade} {peca.UnidadeMedida}.");
                    }
                    saldoPosterior = saldoAnterior - dto.Quantidade;
                    break;

                case TipoMovimentacao.Ajuste:
                    saldoPosterior = dto.Quantidade; // No ajuste, a quantidade informada é o novo saldo real
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(dto.Tipo), "Tipo de movimentação de estoque inválido.");
            }

            peca.QuantidadeAtual = saldoPosterior;
            await _pecasRepository.Update(peca);

            var observacaoPadrao = dto.Tipo switch
            {
                TipoMovimentacao.Entrada => "Entrada / Compra de estoque",
                TipoMovimentacao.Saida when dto.GerarLancamentoFinanceiro => "Venda direta / Balcão",
                TipoMovimentacao.Saida => "Saída avulsa de estoque",
                _ => "Ajuste manual"
            };

            var movimentacao = new MovimentacoesEstoque
            {
                ID_Peca = peca.ID_Peca,
                Tipo = dto.Tipo,
                Quantidade = dto.Tipo == TipoMovimentacao.Ajuste ? Math.Abs(saldoPosterior - saldoAnterior) : dto.Quantidade,
                SaldoAnterior = saldoAnterior,
                SaldoPosterior = saldoPosterior,
                ID_Servico = dto.ID_Servico,
                Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? observacaoPadrao : dto.Observacao.Trim(),
                ID_Usuario = dto.ID_Usuario,
                DataMovimentacao = DateTime.UtcNow
            };

            await _pecasRepository.AdicionarMovimentacao(movimentacao);

            if (dto.GerarLancamentoFinanceiro && !dto.ID_Servico.HasValue && _financeiroService != null)
            {
                var hoje = DateOnly.FromDateTime(DateTime.Now);
                var vencimento = dto.DataVencimento ?? hoje;

                if (dto.Tipo == TipoMovimentacao.Entrada)
                {
                    var custoUnitario = (dto.NovoPrecoCusto.HasValue && dto.NovoPrecoCusto.Value > 0)
                        ? dto.NovoPrecoCusto.Value
                        : peca.PrecoCusto;
                    var valorTotal = Math.Round(dto.Quantidade * custoUnitario, 2);

                    if (valorTotal > 0)
                    {
                        await _financeiroService.CadastrarLancamento(new CadastrarLancamentoDTO
                        {
                            Tipo = TipoLancamento.Despesa,
                            Descricao = $"Compra de Estoque: {peca.Nome} ({dto.Quantidade:0.##} {peca.UnidadeMedida})",
                            Valor = valorTotal,
                            DataVencimento = vencimento,
                            DataPagamento = dto.JaPago ? hoje : null,
                            Status = dto.JaPago ? StatusLancamento.Pago : StatusLancamento.Pendente,
                            FormaPagamento = dto.FormaPagamento,
                            Categoria = "Compra de Peças / Estoque",
                            ID_MovimentacaoEstoque = movimentacao.ID_Movimentacao,
                            Observacoes = string.IsNullOrWhiteSpace(dto.Observacao)
                                ? $"SKU: {peca.CodigoSKU} · {dto.Quantidade:0.##} × R$ {custoUnitario:N2}"
                                : $"SKU: {peca.CodigoSKU} · {dto.Observacao.Trim()}"
                        });
                    }
                }
                else if (dto.Tipo == TipoMovimentacao.Saida)
                {
                    var precoUnitario = (dto.ValorUnitarioVenda.HasValue && dto.ValorUnitarioVenda.Value > 0)
                        ? dto.ValorUnitarioVenda.Value
                        : peca.PrecoVenda;
                    var valorTotal = Math.Round(dto.Quantidade * precoUnitario, 2);

                    if (valorTotal > 0)
                    {
                        await _financeiroService.CadastrarLancamento(new CadastrarLancamentoDTO
                        {
                            Tipo = TipoLancamento.Receita,
                            Descricao = $"Venda Balcão: {peca.Nome} ({dto.Quantidade:0.##} {peca.UnidadeMedida})",
                            Valor = valorTotal,
                            DataVencimento = vencimento,
                            DataPagamento = dto.JaPago ? hoje : null,
                            Status = dto.JaPago ? StatusLancamento.Pago : StatusLancamento.Pendente,
                            FormaPagamento = dto.FormaPagamento,
                            Categoria = "Venda de Peças (Balcão)",
                            ID_MovimentacaoEstoque = movimentacao.ID_Movimentacao,
                            Observacoes = string.IsNullOrWhiteSpace(dto.Observacao)
                                ? $"SKU: {peca.CodigoSKU} · {dto.Quantidade:0.##} × R$ {precoUnitario:N2}"
                                : $"SKU: {peca.CodigoSKU} · {dto.Observacao.Trim()}"
                        });
                    }
                }
            }

            return true;
        }

        public async Task<IEnumerable<HistoricoMovimentacaoDTO>> ObterHistorico(int idPeca)
        {
            var movimentacoes = await _pecasRepository.ObterHistoricoPorPeca(idPeca);

            return movimentacoes.Select(m => new HistoricoMovimentacaoDTO
            {
                ID_Movimentacao = m.ID_Movimentacao,
                ID_Peca = m.ID_Peca,
                PecaNome = m.Peca?.Nome ?? "N/A",
                CodigoSKU = m.Peca?.CodigoSKU ?? "N/A",
                Tipo = m.Tipo,
                Quantidade = m.Quantidade,
                SaldoAnterior = m.SaldoAnterior,
                SaldoPosterior = m.SaldoPosterior,
                ID_Servico = m.ID_Servico,
                Observacao = m.Observacao,
                UsuarioNome = m.Usuario?.Nome ?? "Sistema",
                DataMovimentacao = m.DataMovimentacao
            });
        }

        public async Task<IEnumerable<Pecas>> ObterParaAutocomplete(string? termo)
        {
            var query = await _pecasRepository.ObterTodasAtivas();
            if (!string.IsNullOrWhiteSpace(termo))
            {
                var t = termo.Trim().ToLower();
                query = query.Where(p => p.Nome.ToLower().Contains(t) || p.CodigoSKU.ToLower().Contains(t));
            }

            return query.Take(20);
        }

        public async Task<bool> DebitarPecaPorServico(int idPeca, decimal quantidade, int idServico, int? idUsuario = null)
        {
            if (quantidade <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade para débito de peça deve ser maior que zero.");

            var dto = new MovimentarEstoqueDTO
            {
                ID_Peca = idPeca,
                Tipo = TipoMovimentacao.Saida,
                Quantidade = quantidade,
                ID_Servico = idServico,
                Observacao = $"Aplicação na Ordem de Serviço #{idServico}",
                ID_Usuario = idUsuario
            };

            return await MovimentarEstoque(dto);
        }

        public async Task<bool> EstornarPecaPorServico(int idPeca, decimal quantidade, int idServico, int? idUsuario = null)
        {
            if (quantidade <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade para estorno de peça deve ser maior que zero.");

            var dto = new MovimentarEstoqueDTO
            {
                ID_Peca = idPeca,
                Tipo = TipoMovimentacao.Entrada,
                Quantidade = quantidade,
                ID_Servico = idServico,
                Observacao = $"Estorno / Remoção da Ordem de Serviço #{idServico}",
                ID_Usuario = idUsuario
            };

            return await MovimentarEstoque(dto);
        }
    }
}
