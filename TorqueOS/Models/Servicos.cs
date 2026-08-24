using TorqueOS_Domain.DTOs.Clientes;

namespace TorqueOS.Models
{
    public class Servicos
    {
        public int ID_Servico { get; set; }
        public CadastrarClientesDTO? ID_Cliente { get; set; }
        public Veiculos? ID_Veiculo { get; set; }
        public int? Cod_Pedido { get; set; }
        public DateOnly Dt_Entrada { get; set; }
        public DateOnly? Dt_Saida { get; set; }
        public StatusServico? Status { get; set; }
        public TimeOnly? Duracao { get; set; }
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
