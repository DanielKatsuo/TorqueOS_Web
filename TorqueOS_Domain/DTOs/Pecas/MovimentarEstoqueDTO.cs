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
    }
}
