using System;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Pecas : ITenantEntity
    {
        [Key]
        public int ID_Peca { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public string CodigoSKU { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string UnidadeMedida { get; set; } = "UN";
        public decimal QuantidadeAtual { get; set; } = 0;
        public decimal QuantidadeMinima { get; set; } = 1;
        public decimal PrecoCusto { get; set; } = 0;
        public decimal PrecoVenda { get; set; } = 0;
        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

        public bool EstaAbaixoDoMinimo => QuantidadeAtual <= QuantidadeMinima;
    }
}
