using System.ComponentModel.DataAnnotations;

namespace TorqueOS_Domain.Entities
{
    public class ItensServico
    {
        [Key]
        public int ID_ItemServico { get; set; }
        public Servicos? ID_Servico { get; set; }
        public string? Tipo { get; set; }
        public string? Descricao { get; set; }
        public DateOnly? DT_Item { get; set; }
        public decimal? Quantidade { get; set; }
        public decimal? Valor_Unitario { get; set; }
        public decimal? Valor_Total { get; set; }
        public int? ID_Peca { get; set; }
        public Pecas? Peca { get; set; }
    }
}
