using System;
using TorqueOS_Domain.Entities;

namespace TorqueOS_Domain.DTOs.Pecas
{
    public class MovimentarEstoqueDTO
    {
        public int ID_Peca { get; set; }
        public TipoMovimentacao Tipo { get; set; } = TipoMovimentacao.Entrada;
        public decimal Quantidade { get; set; }
        public int? ID_Servico { get; set; }
        public string? Observacao { get; set; }
        public int? ID_Usuario { get; set; }
        public decimal? NovoPrecoCusto { get; set; }

        // Integração Financeira (Entrada/Compra ou Venda Direta/Balcão)
        public bool GerarLancamentoFinanceiro { get; set; }
        public decimal? ValorUnitarioVenda { get; set; }
        public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;
        public bool JaPago { get; set; } = true;
        public DateOnly? DataVencimento { get; set; }
    }
}
