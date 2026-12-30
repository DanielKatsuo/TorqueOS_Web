using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TorqueOS_Domain.Entities;

namespace TorqueOS.Models.Financeiro
{
    public class FinanceiroDashboardViewModel
    {
        public int MesAtual { get; set; }
        public int AnoAtual { get; set; }
        public string AbaAtiva { get; set; } = "todos"; // todos, receber, pagar, dre

        // KPIs do Mês
        public decimal SaldoEmCaixa { get; set; } // Total Recebido - Total Pago
        public decimal TotalAReceber { get; set; } // Previsto a receber no mês (inclui pendente e pago)
        public decimal RecebidoNoMes { get; set; } // Receitas com status Pago no mês
        public decimal PendenteReceber { get; set; } // Receitas pendentes do mês
        public decimal TotalAPagar { get; set; } // Previsto a pagar no mês (inclui pendente e pago)
        public decimal PagoNoMes { get; set; } // Despesas com status Pago no mês
        public decimal PendentePagar { get; set; } // Despesas pendentes do mês
        public decimal TotalAtrasado { get; set; } // Total a receber que já venceu e não foi pago

        public List<LancamentoItemViewModel> Lancamentos { get; set; } = new();
        public DREViewModel DRE { get; set; } = new();
    }

    public class LancamentoItemViewModel
    {
        public int ID_Lancamento { get; set; }
        public TipoLancamento Tipo { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateOnly DataVencimento { get; set; }
        public DateOnly? DataPagamento { get; set; }
        public StatusLancamento Status { get; set; }
        public FormaPagamento FormaPagamento { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int? ID_Servico { get; set; }
        public int? ID_Cliente { get; set; }
        public int? ID_MovimentacaoEstoque { get; set; }
        public string? ClienteNome { get; set; }
        public string? VeiculoInfo { get; set; }
        public string? Observacoes { get; set; }
    }

    public class CadastrarLancamentoViewModel
    {
        public int? ID_Lancamento { get; set; }

        [Required(ErrorMessage = "O tipo do lançamento é obrigatório.")]
        public TipoLancamento Tipo { get; set; } = TipoLancamento.Receita;

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O valor é obrigatório.")]
        [Range(0.01, 99999999.99, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "A data de vencimento é obrigatória.")]
        public DateTime DataVencimento { get; set; } = DateTime.Today;

        public DateTime? DataPagamento { get; set; }

        public StatusLancamento Status { get; set; } = StatusLancamento.Pendente;

        public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public string Categoria { get; set; } = string.Empty;

        public int? ID_Cliente { get; set; }
        public int? ID_Servico { get; set; }

        [StringLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres.")]
        public string? Observacoes { get; set; }
    }

    public class DarBaixaViewModel
    {
        [Required]
        public int ID_Lancamento { get; set; }

        [Required(ErrorMessage = "A data de pagamento é obrigatória.")]
        public DateTime DataPagamento { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
        public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;
    }

    public class DREViewModel
    {
        public decimal ReceitaBruta { get; set; }
        public decimal CustoPecasInsumos { get; set; }
        public decimal MargemContribuicao => ReceitaBruta - CustoPecasInsumos;
        public decimal DespesasOperacionais { get; set; }
        public decimal ResultadoLiquido => MargemContribuicao - DespesasOperacionais;

        public List<DRECategoriaItem> DetalhamentoReceitas { get; set; } = new();
        public List<DRECategoriaItem> DetalhamentoDespesas { get; set; } = new();
    }

    public class DRECategoriaItem
    {
        public string Categoria { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public decimal Percentual { get; set; }
    }
}
