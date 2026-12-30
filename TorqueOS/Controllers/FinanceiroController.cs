using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TorqueOS.Models.Financeiro;
using TorqueOS_Domain.DTOs.Financeiro;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Infra;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;

namespace TorqueOS.Controllers
{
    [Authorize(Policy = "Modulo:Financeiro")]
    [Controller]
    public class FinanceiroController(
        IFinanceiroRepository financeiroRepository,
        IFinanceiroService financeiroService,
        DataContext context,
        ILogger<FinanceiroController> logger) : Controller
    {
        private readonly IFinanceiroRepository _financeiroRepository = financeiroRepository;
        private readonly IFinanceiroService _financeiroService = financeiroService;
        private readonly DataContext _context = context;
        private readonly ILogger<FinanceiroController> _logger = logger;

        public async Task<IActionResult> Index(int? mes, int? ano, string? aba, int? tipo, int? status)
        {
            var hoje = DateTime.Today;
            int mesSelecionado = (mes.HasValue && mes.Value >= 1 && mes.Value <= 12) ? mes.Value : hoje.Month;
            int anoSelecionado = (ano.HasValue && ano.Value >= 2000 && ano.Value <= 2100) ? ano.Value : hoje.Year;
            string abaSelecionada = string.IsNullOrEmpty(aba) ? "todos" : aba.ToLower();

            var dataInicio = new DateOnly(anoSelecionado, mesSelecionado, 1);
            var dataFim = dataInicio.AddMonths(1).AddDays(-1);

            TipoLancamento? tipoFiltro = (tipo.HasValue && Enum.IsDefined(typeof(TipoLancamento), tipo.Value))
                ? (TipoLancamento)tipo.Value
                : null;
            if (abaSelecionada == "receber") tipoFiltro = TipoLancamento.Receita;
            else if (abaSelecionada == "pagar") tipoFiltro = TipoLancamento.Despesa;

            StatusLancamento? statusFiltro = (status.HasValue && Enum.IsDefined(typeof(StatusLancamento), status.Value))
                ? (StatusLancamento)status.Value
                : null;

            // Busca todos os lançamentos do mês para cálculo dos KPIs
            var lancamentosMes = (await _financeiroRepository.ObterLancamentosPorPeriodo(dataInicio, dataFim)).ToList();

            // Calcula status de atrasados em memória (sem mutar banco em requisição HTTP GET)
            var hojeDateOnly = DateOnly.FromDateTime(hoje);
            foreach (var l in lancamentosMes)
            {
                if (l.Status == StatusLancamento.Pendente && l.DataVencimento < hojeDateOnly)
                {
                    l.Status = StatusLancamento.Atrasado;
                }
            }

            // KPIs (desconsiderando lançamentos cancelados para não distorcer faturamento/contas)
            var lancamentosAtivos = lancamentosMes.Where(l => l.Status != StatusLancamento.Cancelado).ToList();

            var receitasPagas = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Receita && l.Status == StatusLancamento.Pago).Sum(l => l.Valor);
            var despesasPagas = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Despesa && l.Status == StatusLancamento.Pago).Sum(l => l.Valor);

            var totalAReceber = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Receita).Sum(l => l.Valor);
            var pendenteReceber = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Receita && l.Status != StatusLancamento.Pago).Sum(l => l.Valor);

            var totalAPagar = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Despesa).Sum(l => l.Valor);
            var pendentePagar = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Despesa && l.Status != StatusLancamento.Pago).Sum(l => l.Valor);

            var totalAtrasado = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Receita && l.Status == StatusLancamento.Atrasado).Sum(l => l.Valor);

            // Filtragem da lista para exibição
            var listaFiltrada = lancamentosMes.AsEnumerable();
            if (tipoFiltro.HasValue)
            {
                listaFiltrada = listaFiltrada.Where(l => l.Tipo == tipoFiltro.Value);
            }
            if (statusFiltro.HasValue)
            {
                listaFiltrada = listaFiltrada.Where(l => l.Status == statusFiltro.Value);
            }

            var lancamentosViewModels = listaFiltrada.Select(l => new LancamentoItemViewModel
            {
                ID_Lancamento = l.ID_Lancamento,
                Tipo = l.Tipo,
                Descricao = l.Descricao,
                Valor = l.Valor,
                DataVencimento = l.DataVencimento,
                DataPagamento = l.DataPagamento,
                Status = l.Status,
                FormaPagamento = l.FormaPagamento,
                Categoria = l.Categoria,
                ID_Servico = l.ID_Servico,
                ID_Cliente = l.ID_Cliente,
                ID_MovimentacaoEstoque = l.ID_MovimentacaoEstoque,
                ClienteNome = l.Cliente?.Nome,
                VeiculoInfo = l.Servico?.ID_Veiculo != null ? $"{l.Servico.ID_Veiculo.Modelo} ({l.Servico.ID_Veiculo.Placa})" : null,
                Observacoes = l.Observacoes
            }).ToList();

            // Cálculo DRE do Mês (somente lançamentos ativos / não cancelados)
            var dre = new DREViewModel
            {
                ReceitaBruta = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Receita).Sum(l => l.Valor),
                CustoPecasInsumos = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Despesa && (l.Categoria?.ToLower().Contains("peça") == true || l.Categoria?.ToLower().Contains("peca") == true || l.Categoria?.ToLower().Contains("fornecedor") == true || l.Categoria?.ToLower().Contains("estoque") == true)).Sum(l => l.Valor),
                DespesasOperacionais = lancamentosAtivos.Where(l => l.Tipo == TipoLancamento.Despesa && !(l.Categoria?.ToLower().Contains("peça") == true || l.Categoria?.ToLower().Contains("peca") == true || l.Categoria?.ToLower().Contains("fornecedor") == true || l.Categoria?.ToLower().Contains("estoque") == true)).Sum(l => l.Valor)
            };

            // Categorias agrupadas DRE
            if (dre.ReceitaBruta > 0)
            {
                dre.DetalhamentoReceitas = lancamentosAtivos
                    .Where(l => l.Tipo == TipoLancamento.Receita)
                    .GroupBy(l => string.IsNullOrEmpty(l.Categoria) ? "Outros" : l.Categoria)
                    .Select(g => new DRECategoriaItem
                    {
                        Categoria = g.Key,
                        Valor = g.Sum(x => x.Valor),
                        Percentual = Math.Round((g.Sum(x => x.Valor) / dre.ReceitaBruta) * 100, 1)
                    })
                    .OrderByDescending(x => x.Valor)
                    .ToList();
            }

            var totalDespesas = dre.CustoPecasInsumos + dre.DespesasOperacionais;
            if (totalDespesas > 0)
            {
                dre.DetalhamentoDespesas = lancamentosAtivos
                    .Where(l => l.Tipo == TipoLancamento.Despesa)
                    .GroupBy(l => string.IsNullOrEmpty(l.Categoria) ? "Outros" : l.Categoria)
                    .Select(g => new DRECategoriaItem
                    {
                        Categoria = g.Key,
                        Valor = g.Sum(x => x.Valor),
                        Percentual = Math.Round((g.Sum(x => x.Valor) / totalDespesas) * 100, 1)
                    })
                    .OrderByDescending(x => x.Valor)
                    .ToList();
            }

            var viewModel = new FinanceiroDashboardViewModel
            {
                MesAtual = mesSelecionado,
                AnoAtual = anoSelecionado,
                AbaAtiva = abaSelecionada,
                SaldoEmCaixa = receitasPagas - despesasPagas,
                TotalAReceber = totalAReceber,
                RecebidoNoMes = receitasPagas,
                PendenteReceber = pendenteReceber,
                TotalAPagar = totalAPagar,
                PagoNoMes = despesasPagas,
                PendentePagar = pendentePagar,
                TotalAtrasado = totalAtrasado,
                Lancamentos = lancamentosViewModels,
                DRE = dre
            };

            // Carrega Clientes (AsNoTracking) para o modal de cadastro
            ViewBag.Clientes = await _context.Cliente.AsNoTracking().OrderBy(c => c.Nome).Take(500).ToListAsync();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(CadastrarLancamentoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            try
            {
                var dto = new CadastrarLancamentoDTO
                {
                    Tipo = model.Tipo,
                    Descricao = model.Descricao,
                    Valor = model.Valor,
                    DataVencimento = DateOnly.FromDateTime(model.DataVencimento),
                    DataPagamento = model.DataPagamento.HasValue ? DateOnly.FromDateTime(model.DataPagamento.Value) : null,
                    Status = model.Status,
                    FormaPagamento = model.FormaPagamento,
                    Categoria = model.Categoria,
                    ID_Cliente = model.ID_Cliente,
                    ID_Servico = model.ID_Servico,
                    Observacoes = model.Observacoes
                };

                await _financeiroService.CadastrarLancamento(dto);
                return Json(new { success = true, message = "Lançamento cadastrado com sucesso!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar lançamento financeiro.");
                return Json(new { success = false, message = "Não foi possível cadastrar o lançamento no momento." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DarBaixa(DarBaixaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dados inválidos para baixa." });
            }

            try
            {
                var dto = new BaixaLancamentoDTO
                {
                    ID_Lancamento = model.ID_Lancamento,
                    DataPagamento = DateOnly.FromDateTime(model.DataPagamento),
                    FormaPagamento = model.FormaPagamento
                };

                var ok = await _financeiroService.DarBaixaLancamento(dto);
                if (ok)
                {
                    return Json(new { success = true, message = "Baixa realizada com sucesso!" });
                }
                return Json(new { success = false, message = "Lançamento não encontrado." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao dar baixa no lançamento {Id}.", model.ID_Lancamento);
                return Json(new { success = false, message = "Não foi possível realizar a baixa no momento." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ObterParaEdicao(int id)
        {
            var lancamento = await _financeiroService.ObterPorId(id);
            if (lancamento == null) return NotFound("Lançamento não encontrado.");

            return Json(new
            {
                id_Lancamento = lancamento.ID_Lancamento,
                tipo = (int)lancamento.Tipo,
                descricao = lancamento.Descricao,
                valor = lancamento.Valor,
                dataVencimento = lancamento.DataVencimento.ToString("yyyy-MM-dd"),
                dataPagamento = lancamento.DataPagamento?.ToString("yyyy-MM-dd"),
                status = (int)lancamento.Status,
                formaPagamento = (int)lancamento.FormaPagamento,
                categoria = lancamento.Categoria,
                id_Cliente = lancamento.ID_Cliente,
                observacoes = lancamento.Observacoes
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SalvarEdicao(int id, CadastrarLancamentoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(" ", errors) });
            }

            try
            {
                var dto = new CadastrarLancamentoDTO
                {
                    Tipo = model.Tipo,
                    Descricao = model.Descricao,
                    Valor = model.Valor,
                    DataVencimento = DateOnly.FromDateTime(model.DataVencimento),
                    DataPagamento = model.DataPagamento.HasValue ? DateOnly.FromDateTime(model.DataPagamento.Value) : null,
                    Status = model.Status,
                    FormaPagamento = model.FormaPagamento,
                    Categoria = model.Categoria,
                    ID_Cliente = model.ID_Cliente,
                    Observacoes = model.Observacoes
                };

                var ok = await _financeiroService.AtualizarLancamento(id, dto);
                if (ok)
                {
                    return Json(new { success = true, message = "Lançamento atualizado com sucesso!" });
                }
                return Json(new { success = false, message = "Lançamento não encontrado para atualização." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar lançamento {Id}.", id);
                return Json(new { success = false, message = "Não foi possível atualizar o lançamento no momento." });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                var ok = await _financeiroService.ExcluirLancamento(id);
                if (ok)
                {
                    return Json(new { success = true, message = "Lançamento excluído com sucesso!" });
                }
                return Json(new { success = false, message = "Lançamento não encontrado para exclusão." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir lançamento {Id}.", id);
                return Json(new { success = false, message = "Não foi possível excluir o lançamento no momento." });
            }
        }
    }
}
