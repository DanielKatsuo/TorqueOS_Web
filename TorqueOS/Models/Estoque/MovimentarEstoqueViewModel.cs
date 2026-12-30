using System;
using System.ComponentModel.DataAnnotations;
using TorqueOS_Domain.Entities;

namespace TorqueOS.Models.Estoque
{
    public class MovimentarEstoqueViewModel
    {
        [Required(ErrorMessage = "A peça deve ser informada.")]
        public int ID_Peca { get; set; }

        [Required(ErrorMessage = "O tipo de movimentação é obrigatório.")]
        public TipoMovimentacao Tipo { get; set; } = TipoMovimentacao.Entrada;

        [Required(ErrorMessage = "A quantidade é obrigatória.")]
        [Range(0.01, 999999, ErrorMessage = "A quantidade deve ser maior que zero.")]
        public decimal Quantidade { get; set; }

        [Range(0, 999999.99, ErrorMessage = "O novo preço de custo deve ser positivo.")]
        public decimal? NovoPrecoCusto { get; set; }

        [StringLength(255, ErrorMessage = "A observação deve ter no máximo 255 caracteres.")]
        public string? Observacao { get; set; }

        // Integração Financeira
        public bool GerarLancamentoFinanceiro { get; set; }

        [Range(0, 999999.99, ErrorMessage = "O preço unitário de venda deve ser positivo.")]
        public decimal? ValorUnitarioVenda { get; set; }

        public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;
        public bool JaPago { get; set; } = true;
        public DateTime? DataVencimento { get; set; }
    }
}
