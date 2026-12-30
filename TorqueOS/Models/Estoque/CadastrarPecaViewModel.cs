using System;
using System.ComponentModel.DataAnnotations;
using TorqueOS_Domain.Entities;

namespace TorqueOS.Models.Estoque
{
    public class CadastrarPecaViewModel
    {
        public int ID_Peca { get; set; }

        [Required(ErrorMessage = "O código/SKU é obrigatório.")]
        [StringLength(50, ErrorMessage = "O SKU deve ter no máximo 50 caracteres.")]
        public string CodigoSKU { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome da peça é obrigatório.")]
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        [StringLength(50, ErrorMessage = "A categoria deve ter no máximo 50 caracteres.")]
        public string Categoria { get; set; } = string.Empty;

        [StringLength(10)]
        public string UnidadeMedida { get; set; } = "UN";

        [Range(0, 999999, ErrorMessage = "A quantidade inicial não pode ser negativa.")]
        public decimal QuantidadeAtual { get; set; } = 0;

        [Range(0, 999999, ErrorMessage = "A quantidade mínima não pode ser negativa.")]
        public decimal QuantidadeMinima { get; set; } = 1;

        [Range(0, 999999.99, ErrorMessage = "O preço de custo não pode ser negativo.")]
        public decimal PrecoCusto { get; set; } = 0;

        [Range(0, 999999.99, ErrorMessage = "O preço de venda não pode ser negativo.")]
        public decimal PrecoVenda { get; set; } = 0;

        public bool Ativo { get; set; } = true;

        // Integração Financeira opcional para o estoque inicial
        public bool GerarDespesaEstoqueInicial { get; set; }
        public FormaPagamento FormaPagamento { get; set; } = FormaPagamento.Pix;
        public bool JaPago { get; set; } = true;
        public DateTime? DataVencimento { get; set; }
    }
}
