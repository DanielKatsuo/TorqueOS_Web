using System;
using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public enum TipoMovimentacao
    {
        Entrada = 1,
        Saida = 2,
        Ajuste = 3
    }

    public class MovimentacoesEstoque : ITenantEntity
    {
        [Key]
        public int ID_Movimentacao { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public int ID_Peca { get; set; }
        public Pecas? Peca { get; set; }
        public TipoMovimentacao Tipo { get; set; }
        public decimal Quantidade { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoPosterior { get; set; }
        public int? ID_Servico { get; set; }
        public Servicos? Servico { get; set; }
        public string? Observacao { get; set; }
        public int? ID_Usuario { get; set; }
        public Usuarios? Usuario { get; set; }
        public DateTime DataMovimentacao { get; set; } = DateTime.UtcNow;
    }
}
