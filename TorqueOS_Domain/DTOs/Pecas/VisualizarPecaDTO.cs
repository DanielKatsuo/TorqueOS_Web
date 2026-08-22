using System;

namespace TorqueOS_Domain.DTOs.Pecas
{
    public class VisualizarPecaDTO
    {
        public int ID_Peca { get; set; }
        public string CodigoSKU { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string UnidadeMedida { get; set; } = "UN";
        public decimal QuantidadeAtual { get; set; }
        public decimal QuantidadeMinima { get; set; }
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public bool Ativo { get; set; }
        public bool EstaAbaixoDoMinimo => QuantidadeAtual <= QuantidadeMinima;
        public decimal MargemLucroReais => PrecoVenda - PrecoCusto;
        public decimal MargemLucroPercentual => PrecoCusto > 0 ? ((PrecoVenda - PrecoCusto) / PrecoCusto) * 100 : 0;
        public DateTime DataCriacao { get; set; }
    }
}
