using System;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.DTOs.Financeiro
{
    public class CadastrarLancamentoDTO
    {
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
        public string? Observacoes { get; set; }
    }

    public class BaixaLancamentoDTO
    {
        public int ID_Lancamento { get; set; }
        public DateOnly DataPagamento { get; set; }
        public FormaPagamento FormaPagamento { get; set; }
    }
}