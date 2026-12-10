using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class Servicos : ITenantEntity
    {
        [Key]
        public int ID_Servico { get; set; }
        public int EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
        public Clientes? ID_Cliente { get; set; }
        public Veiculos? ID_Veiculo { get; set; }
        public int? Cod_Pedido { get; set; }
        public DateOnly Dt_Entrada { get; set; }
        public DateOnly? Dt_Saida { get; set; }
        public StatusServico? Status { get; set; }
        public TimeOnly? Duracao { get; set; }

        public int? Quilometragem { get; set; }
        public string? DefeitoReclamado { get; set; }
        public string? Diagnostico { get; set; }
        public decimal? Desconto { get; set; }
    }

    public enum StatusServico
    {
        NaFila = 0,
        EmAndamento = 1,
        Concluido = 2,
        Cancelado = 3,
        Orcamento = 4
    }
}
